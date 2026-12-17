using Microsoft.EntityFrameworkCore;
using PALearn.Data;
using PALearn.Infrastructures;

namespace PALearn.Services;

public class ChatCleanupService(
    IServiceScopeFactory scopeFactory,
    IWebHostEnvironment env,
    ILogger<ChatCleanupService> logger)
    : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var timer = new PeriodicTimer(TimeSpan.FromHours(1));
        do
        {
            try { await CleanAsync(stoppingToken); }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                logger.LogError(ex, "Chat cleanup failed");   // never let one bad run kill the service
            }
        }
        while (await timer.WaitForNextTickAsync(stoppingToken));
    }

    private async Task CleanAsync(CancellationToken ct)
    {
        using var scope = scopeFactory.CreateScope();   // DbContext is scoped, so make one per run
        var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
        var now = DateTime.UtcNow;

        var ids = await db.Conversations.Where(ChatRules.Expired(now)).Select(c => c.Id).ToListAsync(ct);
        if (ids.Count == 0) return;

        await db.Messages.Where(m => ids.Contains(m.ConversationId)).ExecuteDeleteAsync(ct);

        // before marking as deleted, so a failed file delete is retried on the next run
        foreach (var id in ids) ChatAttachments.DeleteAll(env, id);

        await db.Conversations.Where(c => ids.Contains(c.Id))
            .ExecuteUpdateAsync(s => s.SetProperty(c => c.DeletedAt, now), ct);

        logger.LogInformation("Chat cleanup removed messages from {Count} conversation(s)", ids.Count);
    }
}
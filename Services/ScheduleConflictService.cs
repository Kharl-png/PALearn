using Microsoft.EntityFrameworkCore;
using PALearn.Data;
using PALearn.Infrastructures;
using PALearn.Models;

namespace PALearn.Services;

public interface IScheduleConflictService
{
    Task<HashSet<string>> GetConflictingTutorIdsAsync(
        TutoringRequest request, IReadOnlyCollection<string> tutorIds);
}

public class ScheduleConflictService(ApplicationDbContext db) : IScheduleConflictService
{
    public async Task<HashSet<string>> GetConflictingTutorIdsAsync(
        TutoringRequest request, IReadOnlyCollection<string> tutorIds)
    {
        var sessions = await db.TutoringTransactions
            .Include(t => t.Request)
            .Where(t => tutorIds.Contains(t.TutorId)
                && t.RequestId != request.Id && t.Status == TransactionStatus.Ongoing)
            .ToListAsync();

        return sessions
            .Where(t => ScheduleConflicts.HasConflict(
                request.ScheduleDaysMask, request.ScheduleStart, request.ScheduleEnd,
                t.Request.ScheduleDaysMask, t.Request.ScheduleStart, t.Request.ScheduleEnd))
            .Select(t => t.TutorId)
            .ToHashSet();
    }
}
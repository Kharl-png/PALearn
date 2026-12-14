using PALearn.Data;
using PALearn.Models;

namespace PALearn.Services;

public interface IVerificationService
{
    Task SubmitCredentialAsync(string userId, IFormFile file);
}

public class VerificationService(ApplicationDbContext db, IWebHostEnvironment env) : IVerificationService
{
    public async Task SubmitCredentialAsync(string userId, IFormFile file)
    {
        var folder = Path.Combine(env.ContentRootPath, "PrivateUploads", "verification");
        Directory.CreateDirectory(folder);
        var name = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName).ToLowerInvariant()}";

        await using (var stream = File.Create(Path.Combine(folder, name)))
            await file.CopyToAsync(stream);

        db.VerificationRequests.Add(new VerificationRequest
        {
            ApplicantId = userId,
            Type = VerificationType.BasicCredential,
            FilePath = Path.Combine("verification", name)
        });
        await db.SaveChangesAsync();
    }
}
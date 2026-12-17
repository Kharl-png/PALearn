namespace PALearn.Infrastructures;

public static class TransactionFiles
{
    public const long MaxProofBytes = 5 * 1024 * 1024; // 5 MB

    private static readonly string[] ImageTypes = [".jpg", ".jpeg", ".png", ".webp"];

    public static string? ValidateProof(IFormFile? file)
    {
        if (file == null) return "Please attach an image of your proof of payment.";
        if (!ImageTypes.Contains(Path.GetExtension(file.FileName).ToLowerInvariant()))
            return "Proof of payment must be a JPG, PNG or WEBP image.";
        if (file.Length > MaxProofBytes) return "The image cannot be larger than 5 MB.";
        return ChatAttachments.Validate(file);   // also checks the file's real contents
    }

    // folder is "payments" or "materials". Returns the path relative to PrivateUploads.
    public static async Task<string> SaveAsync(IWebHostEnvironment env, string folder, long transactionId, IFormFile file)
    {
        var relative = Path.Combine(folder, transactionId.ToString(),
            Guid.NewGuid().ToString("N") + Path.GetExtension(file.FileName).ToLowerInvariant());
        var full = Path.Combine(env.ContentRootPath, "PrivateUploads", relative);
        Directory.CreateDirectory(Path.GetDirectoryName(full)!);
        await using var target = File.Create(full);
        await file.CopyToAsync(target);
        return relative;
    }

    public static void Delete(IWebHostEnvironment env, string? relativePath)
    {
        if (relativePath == null) return;
        var full = Path.Combine(env.ContentRootPath, "PrivateUploads", relativePath);
        if (File.Exists(full)) File.Delete(full);
    }
}
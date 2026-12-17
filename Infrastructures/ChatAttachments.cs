namespace PALearn.Infrastructures;

public static class ChatAttachments
{
    public const long MaxBytes = 10 * 1024 * 1024; // 10 MB

    // extension -> the bytes a real file of that type starts with
    private static readonly Dictionary<string, byte[]> Allowed = new()
    {
        [".jpg"] = [0xFF, 0xD8, 0xFF],
        [".jpeg"] = [0xFF, 0xD8, 0xFF],
        [".png"] = [0x89, 0x50, 0x4E, 0x47],
        [".webp"] = "RIFF"u8.ToArray(),
        [".pdf"] = "%PDF"u8.ToArray(),
        [".docx"] = [0x50, 0x4B, 0x03, 0x04],
        [".pptx"] = [0x50, 0x4B, 0x03, 0x04]
    };

    public static string? Validate(IFormFile file)
    {
        if (file.Length == 0) return "That file is empty.";
        if (file.Length > MaxBytes) return "The file cannot be larger than 10 MB.";

        if (!Allowed.TryGetValue(Path.GetExtension(file.FileName).ToLowerInvariant(), out var signature))
            return "Only JPG, PNG, WEBP, PDF, DOCX or PPTX files are allowed.";

        var header = new byte[signature.Length];
        using var stream = file.OpenReadStream();
        var read = stream.ReadAtLeast(header, header.Length, throwOnEndOfStream: false);
        return read == header.Length && header.SequenceEqual(signature)
            ? null : "That file's contents don't match its type.";
    }

    // Returns the path relative to PrivateUploads
    public static async Task<string> SaveAsync(IWebHostEnvironment env, long conversationId, IFormFile file)
    {
        var relative = Path.Combine("chat", conversationId.ToString(),
            Guid.NewGuid().ToString("N") + Path.GetExtension(file.FileName).ToLowerInvariant());
        var full = Path.Combine(env.ContentRootPath, "PrivateUploads", relative);
        Directory.CreateDirectory(Path.GetDirectoryName(full)!);
        await using var target = File.Create(full);
        await file.CopyToAsync(target);
        return relative;
    }

    // Call this from the cleanup job when a chat's messages are removed
    public static void DeleteAll(IWebHostEnvironment env, long conversationId)
    {
        var folder = Path.Combine(env.ContentRootPath, "PrivateUploads", "chat", conversationId.ToString());
        if (Directory.Exists(folder)) Directory.Delete(folder, recursive: true);
    }
}
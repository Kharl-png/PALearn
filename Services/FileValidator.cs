namespace PALearn.Services;

public interface IFileValidator
{
    string? Validate(IFormFile file); // null means valid
}

public class FileExtensionValidator : IFileValidator
{
    private static readonly string[] Allowed = [".jpg", ".jpeg", ".png", ".pdf"];

    public string? Validate(IFormFile file) =>
        Allowed.Contains(Path.GetExtension(file.FileName).ToLowerInvariant())
            ? null : "Only JPG, PNG, or PDF files are allowed.";
}

public class FileSizeValidator : IFileValidator
{
    private const long MaxBytes = 5 * 1024 * 1024; // 5 MB

    public string? Validate(IFormFile file) =>
        file.Length <= MaxBytes ? null : "The file cannot be larger than 5 MB.";
}
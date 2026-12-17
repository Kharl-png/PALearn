using Microsoft.AspNetCore.Mvc;

namespace PALearn.Infrastructures;

public static class PrivateFiles
{
    // downloadName: pass it to force a download with that file name
    public static IActionResult Serve(ControllerBase c, IWebHostEnvironment env, string relativePath, string? downloadName = null)
    {
        var root = Path.GetFullPath(Path.Combine(env.ContentRootPath, "PrivateUploads"));
        var full = Path.GetFullPath(Path.Combine(root, relativePath));
        if (!full.StartsWith(root + Path.DirectorySeparatorChar) || !System.IO.File.Exists(full))
            return c.NotFound();

        var type = Path.GetExtension(full).ToLowerInvariant() switch
        {
            ".png" => "image/png",
            ".webp" => "image/webp",
            ".pdf" => "application/pdf",
            ".docx" => "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            ".pptx" => "application/vnd.openxmlformats-officedocument.presentationml.presentation",
            _ => "image/jpeg"
        };
        var result = c.PhysicalFile(full, type);
        if (downloadName != null) result.FileDownloadName = downloadName;
        return result;
    }
}
using Microsoft.AspNetCore.Mvc;

namespace PALearn.Infrastructures;

public static class PrivateFiles
{
	public static IActionResult Serve(ControllerBase c, IWebHostEnvironment env, string relativePath)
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
			_ => "image/jpeg"
		};
		return c.PhysicalFile(full, type);
	}
}
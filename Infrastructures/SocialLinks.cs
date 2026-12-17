namespace PALearn.Infrastructures;

public static class SocialLinks
{
    public static readonly string[] LinkedInHosts = ["linkedin.com"];
    public static readonly string[] FacebookHosts = ["facebook.com", "fb.com", "fb.me"];
    public static readonly string[] GitHubHosts = ["github.com"];

    // Empty input is valid (returns true, normalized = null).
    // allowedHosts = null means any website is fine (only http/https is ever accepted).
    public static bool TryNormalize(string? input, string[]? allowedHosts, out string? normalized)
    {
        normalized = null;
        if (string.IsNullOrWhiteSpace(input)) return true;

        var text = input.Trim();
        if (!text.Contains("://")) text = "https://" + text;

        if (!Uri.TryCreate(text, UriKind.Absolute, out var uri)) return false;
        if (uri.Scheme != Uri.UriSchemeHttps && uri.Scheme != Uri.UriSchemeHttp) return false;

        var host = uri.Host.ToLowerInvariant();
        if (!host.Contains('.')) return false;

        if (allowedHosts != null &&
            !allowedHosts.Any(h => host == h || host.EndsWith("." + h)))
            return false;

        var result = uri.AbsoluteUri;
        if (result.Length > 200) return false;

        normalized = result;
        return true;
    }
}
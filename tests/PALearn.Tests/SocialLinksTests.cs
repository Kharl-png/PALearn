using NUnit.Framework;
using PALearn.Infrastructures;

namespace PALearn.Tests;

[TestFixture]
public class SocialLinksTests
{
    // Tests: a GitHub link without "https://" and an allowed host list of GitHub only.
    // Expected: "https://" is added, the link is accepted, and the normalized URL is returned.
    [Test]
    public void TryNormalize_ValidAllowedHost_ReturnsTrueAndNormalizedUrl()
    {
        var result = SocialLinks.TryNormalize(
            "github.com/org/repo", SocialLinks.GitHubHosts, out var normalized);

        Assert.That(result, Is.True);
        Assert.That(normalized, Is.EqualTo("https://github.com/org/repo"));
    }

    // Tests: a subdomain of an allowed host (www.github.com).
    // Expected: accepted, because the host ends with ".github.com".
    [Test]
    public void TryNormalize_SubdomainOfAllowedHost_ReturnsTrue()
    {
        var result = SocialLinks.TryNormalize(
            "https://www.github.com/org", SocialLinks.GitHubHosts, out var normalized);

        Assert.That(result, Is.True);
        Assert.That(normalized, Is.EqualTo("https://www.github.com/org"));
    }

    // Tests: a look-alike host (notgithub.com) against the GitHub-only list.
    // Expected: rejected, and normalized stays null.
    [Test]
    public void TryNormalize_DisallowedHost_ReturnsFalse()
    {
        var result = SocialLinks.TryNormalize(
            "https://notgithub.com/org/repo", SocialLinks.GitHubHosts, out var normalized);

        Assert.That(result, Is.False);
        Assert.That(normalized, Is.Null);
    }

    // Tests: empty, spaces-only, and null input.
    // Expected: counted as valid (the field is optional), so true, with normalized null.
    [TestCase("")]
    [TestCase("   ")]
    [TestCase(null)]
    public void TryNormalize_EmptyInput_ReturnsTrueWithNullNormalized(string? input)
    {
        var result = SocialLinks.TryNormalize(input, null, out var normalized);

        Assert.That(result, Is.True);
        Assert.That(normalized, Is.Null);
    }

    // Tests: a host with no dot ("localhost").
    // Expected: rejected, since a real website host must contain a dot.
    [Test]
    public void TryNormalize_HostWithoutDot_ReturnsFalse()
    {
        var result = SocialLinks.TryNormalize("localhost", null, out var normalized);

        Assert.That(result, Is.False);
        Assert.That(normalized, Is.Null);
    }

    // Tests: a non-web scheme (ftp://).
    // Expected: rejected, because only http and https are accepted.
    [Test]
    public void TryNormalize_NonHttpScheme_ReturnsFalse()
    {
        var result = SocialLinks.TryNormalize("ftp://github.com/x", null, out var normalized);

        Assert.That(result, Is.False);
        Assert.That(normalized, Is.Null);
    }

    // Tests: a link whose final URL is longer than 200 characters.
    // Expected: rejected, because of the 200-character limit.
    [Test]
    public void TryNormalize_UrlLongerThan200Chars_ReturnsFalse()
    {
        var longLink = "github.com/" + new string('a', 200);

        var result = SocialLinks.TryNormalize(longLink, SocialLinks.GitHubHosts, out var normalized);

        Assert.That(result, Is.False);
        Assert.That(normalized, Is.Null);
    }
}
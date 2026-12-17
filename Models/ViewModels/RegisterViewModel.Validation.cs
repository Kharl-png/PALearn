using System.ComponentModel.DataAnnotations;
using PALearn.Infrastructures;
using PALearn.Services;

namespace PALearn.Models.ViewModels;

public partial class RegisterViewModel : IValidatableObject
{
    public IEnumerable<ValidationResult> Validate(ValidationContext context)
    {
        var resolver = context.GetRequiredService<IAccountTypeResolver>();
        var validators = context.GetRequiredService<IEnumerable<IFileValidator>>();
        var type = resolver.Resolve(Email ?? "");

        if (type == AccountType.Unknown)
            yield return new("Please use your PUP webmail address.", [nameof(Email)]);

        if (!Avatars.Files.ContainsKey(AvatarKey ?? ""))
            yield return new("Please choose an avatar.", [nameof(AvatarKey)]);

        if (type != AccountType.Student) yield break;

        if (string.IsNullOrWhiteSpace(Course))
            yield return new("Please enter your course.", [nameof(Course)]);
        if (YearLevel is null)
            yield return new("Please enter your year level.", [nameof(YearLevel)]);
        if (string.IsNullOrWhiteSpace(Section))
            yield return new("Please enter your section.", [nameof(Section)]);

        if (VerificationFile is null)
            yield return new("Please upload your COR.", [nameof(VerificationFile)]);
        else if (validators.Select(v => v.Validate(VerificationFile)).FirstOrDefault(e => e != null) is { } error)
            yield return new(error, [nameof(VerificationFile)]);
    }
}

internal static class ValidationContextExtensions
{
    public static T GetRequiredService<T>(this ValidationContext context) where T : notnull =>
        (T)(context.GetService(typeof(T))
            ?? throw new InvalidOperationException($"{typeof(T).Name} is not registered."));
}
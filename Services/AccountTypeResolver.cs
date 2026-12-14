namespace PALearn.Services;

public enum AccountType { Unknown, Student, Admin }

public interface IAccountTypeResolver
{
    AccountType Resolve(string email);
}

public class AccountTypeResolver(IConfiguration config, IWebHostEnvironment env) : IAccountTypeResolver
{
    public AccountType Resolve(string email)
    {
        var domain = email.Split('@').Last();
        bool Matches(string key) => domain.Equals(config[key], StringComparison.OrdinalIgnoreCase);

        // Admin-by-domain only works in Development
        if (env.IsDevelopment() && Matches("AdminEmailDomain")) return AccountType.Admin;

        return Matches("StudentEmailDomains") ? AccountType.Student : AccountType.Unknown;
    }
}
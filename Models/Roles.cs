namespace PALearn.Models;

public static class Roles
{
    public const string Student = "Student";
    public const string Tutor = "Tutor";   // granted after the tutor credentials are approved
    public const string Admin = "Admin";
}

public enum AccountType { Student, Admin }
namespace PALearn.Services;

public sealed record AdminUserActionResult(
    bool UserFound,
    string? ErrorMessage = null,
    string? SuccessMessage = null);

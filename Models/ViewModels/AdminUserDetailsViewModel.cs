using PALearn.Models.ViewModels;

namespace PALearn.Models;

public class AdminUserDetailsViewModel
{
    public ApplicationUser User { get; set; } = null!;
    public string Role { get; set; } = "-";
    public bool IsBanned { get; set; }
    public bool IsTempLocked { get; set; }
    public string VerificationStatus { get; set; } = "Unverified"; // Verified / Pending / Unverified
    public UserBan? ActiveBan { get; set; }
    public List<VerificationRequest> Documents { get; set; } = new();
    public string? Search { get; set; }
    public string Filter { get; set; } = "all";

    // the same data the user's own public profile shows
    public ProfileViewModel Profile { get; set; } = null!;
}
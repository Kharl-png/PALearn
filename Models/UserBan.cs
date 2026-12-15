using System.ComponentModel.DataAnnotations;
using PALearn.Infrastructures;

namespace PALearn.Models;

public class UserBan
{
    public long Id { get; set; }

    [Required]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    [Required(ErrorMessage = "Please give a reason."), StringLength(BanPolicy.MaxReasonLength)]
    public string Reason { get; set; } = string.Empty;

    public DateTime BannedAt { get; set; } = DateTime.UtcNow;
    public string? BannedById { get; set; }   // plain string on purpose: avoids a second cascade path to AspNetUsers
    public DateTime? LiftedAt { get; set; }   // null = ban is still active
}
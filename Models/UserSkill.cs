using System.ComponentModel.DataAnnotations;

namespace PALearn.Models;

public class UserSkill
{
    public int Id { get; set; }

    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;

    [Required, MaxLength(40)]
    public string Name { get; set; } = string.Empty;
}
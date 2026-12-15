namespace PALearn.Models;

public class AdminUsersIndexViewModel
{
    public List<ApplicationUser> Users { get; set; } = new();
    public Dictionary<string, string> Roles { get; set; } = new();
    public HashSet<string> Pending { get; set; } = new();
    public string? Search { get; set; }
    public string Filter { get; set; } = "all";
    public DateTimeOffset BanThreshold { get; set; }
}

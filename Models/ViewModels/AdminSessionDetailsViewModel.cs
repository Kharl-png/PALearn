namespace PALearn.Models.ViewModels;

public class PartyStanding
{
    public ApplicationUser User { get; set; } = null!;
    public string Role { get; set; } = "";
    public string State { get; set; } = "Active";   // Active / Banned
}

public class AdminSessionDetailsViewModel
{
    public TutoringTransaction Session { get; set; } = null!;
    public PartyStanding Student { get; set; } = null!;
    public PartyStanding Tutor { get; set; } = null!;
    public List<SessionMaterial> Materials { get; set; } = new();
    public List<SupportTicket> Reports { get; set; } = new();
}
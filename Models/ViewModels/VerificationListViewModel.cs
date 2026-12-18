namespace PALearn.Models.ViewModels;

public class VerificationListViewModel
{
    public string Title { get; set; } = "";
    public string ActionName { get; set; } = "Index";   // which list action the tabs link to
    public VerificationType Type { get; set; }
    public VerificationStatus Status { get; set; }

    public List<VerificationRequest> Requests { get; set; } = [];
    public Dictionary<string, List<string>> SubjectsByUser { get; set; } = [];
    public Dictionary<VerificationStatus, int> Counts { get; set; } = [];
}
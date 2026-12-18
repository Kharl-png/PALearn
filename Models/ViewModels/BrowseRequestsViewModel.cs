using Microsoft.AspNetCore.Mvc.Rendering;

namespace PALearn.Models.ViewModels;

public class BrowseRequestsViewModel
{
    public List<TutoringRequest> Requests { get; set; } = [];
    public HashSet<long> AppliedRequestIds { get; set; } = [];
    public List<SelectListItem> Subjects { get; set; } = [];

    // current filter values (so the form remembers them)
    public string? SubjectId { get; set; }
    public Modality? Modality { get; set; }
    public LocationType? Location { get; set; }
    public decimal? MinBudget { get; set; }
    public decimal? MaxBudget { get; set; }
    public bool MatchMySubjects { get; set; }
    public string? Search { get; set; }
}
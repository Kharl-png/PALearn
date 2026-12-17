using System.ComponentModel.DataAnnotations;

namespace PALearn.Models.ViewModels;

public class RequestListViewModel
{
    public bool ShowArchived { get; set; }
    public List<RequestListItemViewModel> Requests { get; set; } = [];
}

public class RequestListItemViewModel
{
    public long Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string SubjectNames { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
    public decimal Budget { get; set; }
    public RequestStatus Status { get; set; }
    public int ApplicantCount { get; set; }
    public bool HasPendingApplications { get; set; }
    public bool CanEdit { get; set; }
    public bool CanDelete { get; set; }
}

public class RequestDetailsViewModel
{
    public long Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string SubjectNames { get; set; } = string.Empty;
    public RequestStatus Status { get; set; }
    public bool IsArchived { get; set; }
    public decimal Budget { get; set; }
    public int DurationValue { get; set; }
    public DurationUnit DurationUnit { get; set; }
    public string ScheduleText { get; set; } = string.Empty;
    public Modality Modality { get; set; }
    public LocationType Location { get; set; }
    public int StruggleLevel { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool CanEdit { get; set; }
    public bool CanDelete { get; set; }
    public List<ApplicantViewModel> Applicants { get; set; } = [];
}

public class ApplicantViewModel
{
    public long ApplicationId { get; set; }
    public string UserName { get; set; } = string.Empty;
    public byte? YearLevel { get; set; }
    public DateTime AppliedAt { get; set; }
    public string Message { get; set; } = string.Empty;
    public ApplicationStatus Status { get; set; }
    public bool HasScheduleConflict { get; set; }
    public bool CanDecide { get; set; }
    public AcceptApplicantViewModel AcceptForm { get; set; } = new();
}

public class AcceptApplicantViewModel
{
    public long RequestId { get; set; }
    public long ApplicationId { get; set; }

    [Display(Name = "Agreed fee (₱)")]
    [Required(ErrorMessage = "Please enter the agreed fee.")]
    [Range(0.01, 999999.99, ErrorMessage = "The agreed fee must be greater than 0.")]
    public decimal? Fee { get; set; }

    [Display(Name = "Upfront payment (₱)")]
    [Required(ErrorMessage = "Please enter the upfront payment (0 if none).")]
    [Range(0, 999999.99, ErrorMessage = "The upfront payment must be between 0 and the agreed fee.")]
    public decimal? DownPayment { get; set; }
}
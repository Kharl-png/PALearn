
using Microsoft.AspNetCore.Mvc.Rendering;

namespace PALearn.Models.ViewModels;

public class TutorDirectoryViewModel
{
    public string? Search { get; set; }
    public string? SubjectId { get; set; }

    public List<SelectListItem> Subjects { get; set; } = new();

    public List<TutorDirectoryItemViewModel> Tutors { get; set; } = new();
}

public class TutorDirectoryItemViewModel
{
    public string Id { get; set; } = "";
    public string UserName { get; set; } = "";
    public string FullName { get; set; } = "";
    public string Course { get; set; } = "";
    public byte? YearLevel { get; set; }
    public string? Section { get; set; }

    public string AvatarKey { get; set; } = "";
    public string? Bio { get; set; }

    public List<string> Specialties { get; set; } = new();

    public int Completed { get; set; }
    public int Incomplete { get; set; }

    public double? AverageRating { get; set; }
    public int ReviewCount { get; set; }
}

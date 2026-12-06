using System.ComponentModel.DataAnnotations;

namespace PALearn.Models.ViewModels;

public class BecomeTutorViewModel
{
    public List<string> SelectedSubjectIds { get; set; } = [];

    [Required(ErrorMessage = "Please upload a supporting file.")]
    public IFormFile? SupportingFile { get; set; }

    // for display only
    public List<Subject> AllSubjects { get; set; } = [];
}
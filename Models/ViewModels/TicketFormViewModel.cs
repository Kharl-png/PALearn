using System.ComponentModel.DataAnnotations;

namespace PALearn.Models.ViewModels;

public class TicketFormViewModel
{
    public long? TransactionId { get; set; }      // set when reporting from a session
    public string? ReportedUsername { get; set; } // set when reporting from a profile
    public bool IsGeneralSupport { get; set; }

    // display only, refilled by the controller
    public string OtherName { get; set; } = "";
    public string? Receipt { get; set; }

    [StringLength(150, ErrorMessage = "The title cannot exceed 150 characters.")]
    public string? Title { get; set; }            // optional, we make one if blank

    [Required(ErrorMessage = "Please describe your concern.")]
    [StringLength(3000, MinimumLength = 10, ErrorMessage = "Your message must be between 10 and 3000 characters.")]
    public string Description { get; set; } = "";

    public List<IFormFile>? Images { get; set; }
}
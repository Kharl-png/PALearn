using System.ComponentModel.DataAnnotations;

namespace PALearn.Models.ViewModels;

public class TicketFormViewModel
{
    public long TransactionId { get; set; }

    [Required(ErrorMessage = "Please describe what happened.")]
    [StringLength(3000, MinimumLength = 10, ErrorMessage = "Please write between 10 and 3000 characters.")]
    public string Description { get; set; } = string.Empty;

    // display only
    public string OtherName { get; set; } = "";
    public string Receipt { get; set; } = "";
}
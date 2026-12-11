namespace PALearn.Models.ViewModels;

public class ChatListItem
{
    public long ConversationId { get; set; }
    public ApplicationUser Other { get; set; } = null!;
    public string Subtitle { get; set; } = "";
    public string? LastMessage { get; set; }
    public DateTime SortDate { get; set; }
    public string ExpiryNote { get; set; } = "";
}

public class ChatOpenViewModel
{
    public long Id { get; set; }
    public string MyId { get; set; } = "";
    public ApplicationUser Other { get; set; } = null!;
    public string Subtitle { get; set; } = "";
    public string ExpiryNote { get; set; } = "";
    public bool IsClosed { get; set; }
    public long? TransactionId { get; set; }
    public List<Message> Messages { get; set; } = new();
}
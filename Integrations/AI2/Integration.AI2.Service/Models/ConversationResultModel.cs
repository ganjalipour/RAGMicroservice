namespace Integration.AI2.Service.Models;

/// <summary>
/// conversation result model
/// </summary>
public class ConversationResultModel
{
    public bool IsNewConversation { get; set; }
    public string? ConversationId { get; set; }
    public string? Summary { get; set; }
    public DateTime LastConversationDateTime { get; set; }
    public DateTime LastSummarizationDateTime { get; set; }
}

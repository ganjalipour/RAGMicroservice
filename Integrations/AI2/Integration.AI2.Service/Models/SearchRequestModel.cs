namespace Integration.AI2.Service.Models;

/// <summary>
/// Search request model
/// </summary>
public class SearchRequestModel : SearchRequestBase
{
    public int BusinessId { get; set; }
    public int? UserId { get; set; }
    public string? ConversationKey { get; set; }
    public DateTime? LastConversationDateTime { get; set; }
    public DateTime? LastSummarizationDateTime { get; set; }

}

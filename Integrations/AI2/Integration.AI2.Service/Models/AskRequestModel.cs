namespace Integration.AI2.Service.Models;

/// <summary>
/// Input model (replace this comment)
/// </summary>
public class AskRequestModel
{
    public int BusinessId { get; set; }
    public string BusinessName { get; set; }
    public string? BusinessHeadline { get; set; }
    public string? BusinessDescription { get; set; }
    public int? UserId { get; set; }
    public string ConversationKey { get; set; }
    public required string Question { get; set; }

    //public string Model { get; set; } = "gpt-5-mini";
    //public int Temperature { get; set; }
    //public int MaxTokens { get; set; }
}

namespace Integration.AI2.Service.Models;

/// <summary>
/// Outpu model (replace this comment)
/// </summary>
public class AskResponseModel
{
    public required string Answer { get; set; }
    public required int InputTokens { get; set; }
    public required int OutputTokens { get; set; }
    public int TotalTokens => InputTokens + OutputTokens;

}
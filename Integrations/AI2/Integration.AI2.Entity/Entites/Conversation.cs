namespace VatanAI.Integration.AI2.Entity.Entities;

/// <summary>
/// Stores AI-generated summaries of past conversations.
/// Used to provide long-term memory while managing token limits.
/// </summary>
public class Conversation : AppEntity
{
    /// <summary>
    /// Business this summary belongs to (if any)
    /// If this conversation belongs to the customers of our platform (not busiensses) this field is null.
    /// </summary>
    public int BusinessId { get; set; }

    /// <summary>
    /// User Id this summary belongs to (if any)
    /// In some cases user ID is unknown, for example when the AI is chatting with an unknown customer.
    /// </summary>
    public int? UserId { get; set; }

    /// <summary>
    /// An globaly unique tracking key of the conversation (optional)
    /// </summary>
    public string Key { get; set; }

    /// <summary>
    /// AI conversation key like openai conversationId (optional)
    /// </summary>
    public string? ConversationId { get; set; }

    /// <summary>
    /// The AI-generated summary of past conversations
    /// </summary>
    public string? Summary { get; set; }
    public DateTime LastConversationDateTime { get; set; }
    public DateTime LastSummarizationDateTime { get; set; }
}

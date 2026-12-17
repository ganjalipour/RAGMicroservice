namespace VatanAI.Shared.Events.Integrations.AI;

/// <summary>
/// Published when a customer requests human assistance or AI cannot adequately help.
/// Consumed by notification service to alert the business owner.
/// </summary>
public sealed class HandOffRequestedEvent
{
    /// <summary>
    /// Business ID
    /// </summary>
    public int BusinessId { get; set; }

    /// <summary>
    /// Session or call ID for reference
    /// </summary>
    public required string SessionId { get; set; }

    /// <summary>
    /// Channel: "call", "telegram", "whatsapp", etc.
    /// </summary>
    public required string Channel { get; set; }

    /// <summary>
    /// Customer identifier (phone number or Telegram user ID)
    /// </summary>
    public required string CustomerIdentifier { get; set; }

    /// <summary>
    /// Customer name if known
    /// </summary>
    public string? CustomerName { get; set; }

    /// <summary>
    /// Reason for the hand-off request (AI-generated)
    /// </summary>
    public required string Reason { get; set; }

    /// <summary>
    /// Urgency level: "low", "medium", "high"
    /// </summary>
    public string Urgency { get; set; } = "medium";

    /// <summary>
    /// AI-generated summary of the conversation so far
    /// </summary>
    public string? ConversationSummary { get; set; }

    /// <summary>
    /// Deep link to join the conversation (for chat channels)
    /// </summary>
    public string? JoinLink { get; set; }

    /// <summary>
    /// When the hand-off was requested
    /// </summary>
    public DateTime RequestedAt { get; set; }
}

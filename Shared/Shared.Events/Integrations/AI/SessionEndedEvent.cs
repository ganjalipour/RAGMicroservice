namespace VatanAI.Shared.Events.Integrations.AI;

/// <summary>
/// Published when a chat session ends (e.g., Telegram timeout, WhatsApp session end).
/// Consumed by AI Jobs for lead extraction and analytics.
/// </summary>
public sealed class SessionEndedEvent
{
    /// <summary>
    /// Business ID
    /// </summary>
    public int BusinessId { get; set; }

    /// <summary>
    /// Unique session identifier
    /// </summary>
    public required string SessionId { get; set; }

    /// <summary>
    /// Channel: "telegram", "whatsapp", "web", etc.
    /// </summary>
    public required string Channel { get; set; }

    /// <summary>
    /// External user identifier (Telegram user ID, WhatsApp number, etc.)
    /// </summary>
    public required string ExternalUserId { get; set; }

    /// <summary>
    /// Customer name if known
    /// </summary>
    public string? CustomerName { get; set; }

    /// <summary>
    /// Full conversation transcript
    /// </summary>
    public string? Transcript { get; set; }

    /// <summary>
    /// Customer phone number if known
    /// </summary>
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// Customer email if known
    /// </summary>
    public string? Email { get; set; }

    /// <summary>
    /// When the session started
    /// </summary>
    public DateTime StartedAt { get; set; }

    /// <summary>
    /// When the session ended
    /// </summary>
    public DateTime EndedAt { get; set; }

    /// <summary>
    /// Total messages exchanged in the session
    /// </summary>
    public int MessageCount { get; set; }

    /// <summary>
    /// Reason for session end: "timeout", "user_ended", "bot_ended", "hand_off"
    /// </summary>
    public string EndReason { get; set; } = "timeout";
}

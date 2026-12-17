namespace VatanAI.Shared.Events.Integrations.AI;

/// <summary>
/// Event published when an AI processing error occurs.
/// Other services can subscribe to this to take action (e.g., notify admin, disable integration).
/// </summary>
public class AIErrorEvent
{
    /// <summary>
    /// The business ID that encountered the error.
    /// </summary>
    public int BusinessId { get; set; }

    /// <summary>
    /// The conversation ID where the error occurred.
    /// </summary>
    public string? ConversationId { get; set; }

    /// <summary>
    /// The channel (telegram, whatsapp, web, etc.).
    /// </summary>
    public string? Channel { get; set; }

    /// <summary>
    /// Error code for programmatic handling (e.g., "INSUFFICIENT_QUOTA", "INVALID_API_KEY", "RATE_LIMITED").
    /// </summary>
    public string ErrorCode { get; set; } = string.Empty;

    /// <summary>
    /// Human-readable error message.
    /// </summary>
    public string ErrorMessage { get; set; } = string.Empty;

    /// <summary>
    /// The AI provider that returned the error (e.g., "openai", "anthropic").
    /// </summary>
    public string? Provider { get; set; }

    /// <summary>
    /// When the error occurred.
    /// </summary>
    public DateTime OccurredAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Whether this error is recoverable (e.g., rate limit) or permanent (e.g., invalid API key).
    /// </summary>
    public bool IsRecoverable { get; set; }
}

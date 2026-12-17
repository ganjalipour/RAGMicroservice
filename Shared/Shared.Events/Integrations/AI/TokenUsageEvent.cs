namespace VatanAI.Shared.Events.Integrations.AI;

/// <summary>
/// Event published when AI tokens are consumed.
/// Used for billing, monitoring, and analytics.
/// Published by AI services, consumed by Billing service.
/// </summary>
public record TokenUsageEvent
{
    /// <summary>
    /// Unique event identifier for idempotency.
    /// </summary>
    public Guid EventId { get; init; } = Guid.NewGuid();

    /// <summary>
    /// Business ID consuming the tokens.
    /// </summary>
    public required string BusinessId { get; init; }

    /// <summary>
    /// AI provider used (e.g., "openai", "gemini", "deepseek", "anthropic").
    /// </summary>
    public required string Provider { get; init; }

    /// <summary>
    /// Model name (e.g., "gpt-4o-mini", "gemini-2.0-flash", "text-embedding-3-small").
    /// </summary>
    public required string Model { get; init; }

    /// <summary>
    /// Type of AI operation (e.g., "chat", "embedding", "vision", "transcription", "rag_answer", "summarization").
    /// </summary>
    public required string UsageType { get; init; }

    /// <summary>
    /// Number of input/prompt tokens consumed.
    /// </summary>
    public int PromptTokens { get; init; }

    /// <summary>
    /// Number of output/completion tokens generated.
    /// </summary>
    public int CompletionTokens { get; init; }

    /// <summary>
    /// Total tokens (PromptTokens + CompletionTokens).
    /// </summary>
    public int TotalTokens => PromptTokens + CompletionTokens;

    /// <summary>
    /// UTC timestamp when usage occurred.
    /// </summary>
    public DateTime Timestamp { get; init; } = DateTime.UtcNow;

    /// <summary>
    /// Optional conversation ID for chat operations.
    /// </summary>
    public string? ConversationId { get; init; }

    /// <summary>
    /// Optional document ID for RAG/embedding operations.
    /// </summary>
    public long? DocumentId { get; init; }

    /// <summary>
    /// Optional channel (telegram, whatsapp, web, etc.).
    /// </summary>
    public string? Channel { get; init; }

    /// <summary>
    /// Whether this was a fallback from a failed primary provider.
    /// </summary>
    public bool WasFallback { get; init; }

    /// <summary>
    /// Original provider if this was a fallback.
    /// </summary>
    public string? OriginalProvider { get; init; }

    /// <summary>
    /// Additional metadata for debugging/analytics.
    /// </summary>
    public Dictionary<string, string>? Metadata { get; init; }
}

/// <summary>
/// Event published when provider credit balance is low.
/// Triggers alerts and potentially auto-recharge.
/// </summary>
public record ProviderCreditAlertEvent
{
    public Guid EventId { get; init; } = Guid.NewGuid();

    /// <summary>
    /// Provider with low credits (e.g., "openai", "gemini").
    /// </summary>
    public required string Provider { get; init; }

    /// <summary>
    /// Current balance in USD.
    /// </summary>
    public decimal CurrentBalanceUsd { get; init; }

    /// <summary>
    /// Threshold that triggered the alert in USD.
    /// </summary>
    public decimal ThresholdUsd { get; init; }

    /// <summary>
    /// Daily spend rate in USD.
    /// </summary>
    public decimal DailySpendRateUsd { get; init; }

    /// <summary>
    /// Estimated days until credits run out.
    /// </summary>
    public int EstimatedDaysRemaining { get; init; }

    /// <summary>
    /// Alert severity: "warning" (30%), "critical" (10%), "exhausted" (0%).
    /// </summary>
    public required string Severity { get; init; }

    /// <summary>
    /// Suggested top-up amount in USD.
    /// </summary>
    public decimal SuggestedTopUpUsd { get; init; }

    public DateTime Timestamp { get; init; } = DateTime.UtcNow;
}

namespace VatanAI.Shared.Events.Integrations.Call;

/// <summary>
/// Published when a voice call ends. Consumed by AI Jobs to save transcript to ChatHistory.
/// </summary>
public sealed class CallCompletedEvent
{
    public int BusinessId { get; set; }
    public required string CallId { get; set; }
    public required string CustomerNumber { get; set; }
    public string? CalledNumber { get; set; }

    // Transcript data
    public string? Transcript { get; set; }
    public string? StructuredTranscript { get; set; }
    public string? Summary { get; set; }

    // Call metadata
    public int DurationSeconds { get; set; }
    public DateTime StartedAt { get; set; }
    public DateTime EndedAt { get; set; }
    public string Provider { get; set; } = "vapi";
    public string? CallType { get; set; }
    public string? EndReason { get; set; }

    // Analytics
    public decimal? Cost { get; set; }
    public string? RecordingUrl { get; set; }
}

/// <summary>
/// Published when a call tool is executed. For analytics.
/// </summary>
public sealed class CallToolExecutedEvent
{
    public int BusinessId { get; set; }
    public required string CallId { get; set; }
    public required string ToolName { get; set; }
    public bool Success { get; set; }
    public int DurationMs { get; set; }
    public string? ErrorMessage { get; set; }
    public DateTime ExecutedAt { get; set; }
}

namespace VatanAI.Shared.Events.Integrations.AI;

/// <summary>
/// Published when a document has been successfully indexed into the RAG knowledge base.
/// Consumers can use this to update UI, trigger notifications, or perform analytics.
/// </summary>
public record DocumentIndexedEvent
{
    /// <summary>
    /// Unique event ID for idempotency
    /// </summary>
    public Guid EventId { get; init; } = Guid.NewGuid();

    /// <summary>
    /// Business ID that owns this document
    /// </summary>
    public int BusinessId { get; init; }

    /// <summary>
    /// The ObjectMetadata ID from Core service
    /// </summary>
    public long ObjectMetadataId { get; init; }

    /// <summary>
    /// Number of chunks created from the document
    /// </summary>
    public int ChunkCount { get; init; }

    /// <summary>
    /// Total tokens used for embedding generation
    /// </summary>
    public int EmbeddingTokensUsed { get; init; }

    /// <summary>
    /// Whether vision fallback was used for extraction
    /// </summary>
    public bool UsedVisionFallback { get; init; }

    /// <summary>
    /// Document quality score (0.0 - 1.0)
    /// </summary>
    public double QualityScore { get; init; }

    /// <summary>
    /// Original file name/key
    /// </summary>
    public string? FileName { get; init; }

    /// <summary>
    /// MIME type of the indexed document
    /// </summary>
    public string? MimeType { get; init; }

    /// <summary>
    /// Processing duration in milliseconds
    /// </summary>
    public long ProcessingDurationMs { get; init; }

    /// <summary>
    /// When the indexing was completed
    /// </summary>
    public DateTimeOffset IndexedAt { get; init; } = DateTimeOffset.UtcNow;
}

/// <summary>
/// Published when a document fails to be indexed.
/// Allows monitoring systems to track and alert on ingestion failures.
/// </summary>
public record DocumentIndexingFailedEvent
{
    /// <summary>
    /// Unique event ID for idempotency
    /// </summary>
    public Guid EventId { get; init; } = Guid.NewGuid();

    /// <summary>
    /// Business ID
    /// </summary>
    public int BusinessId { get; init; }

    /// <summary>
    /// The ObjectMetadata ID that failed
    /// </summary>
    public long ObjectMetadataId { get; init; }

    /// <summary>
    /// Error message
    /// </summary>
    public string ErrorMessage { get; init; } = string.Empty;

    /// <summary>
    /// Processing step where failure occurred
    /// </summary>
    public string FailedStep { get; init; } = string.Empty;

    /// <summary>
    /// Number of retry attempts made
    /// </summary>
    public int RetryCount { get; init; }

    /// <summary>
    /// Whether this is a permanent failure (no more retries)
    /// </summary>
    public bool IsPermanentFailure { get; init; }

    /// <summary>
    /// When the failure occurred
    /// </summary>
    public DateTimeOffset FailedAt { get; init; } = DateTimeOffset.UtcNow;
}

/// <summary>
/// Published when document chunks are deleted from the knowledge base.
/// </summary>
public record DocumentRemovedFromIndexEvent
{
    /// <summary>
    /// Unique event ID for idempotency
    /// </summary>
    public Guid EventId { get; init; } = Guid.NewGuid();

    /// <summary>
    /// Business ID
    /// </summary>
    public int BusinessId { get; init; }

    /// <summary>
    /// The ObjectMetadata ID that was removed
    /// </summary>
    public long ObjectMetadataId { get; init; }

    /// <summary>
    /// Number of chunks that were deleted
    /// </summary>
    public int ChunksRemoved { get; init; }

    /// <summary>
    /// When the removal occurred
    /// </summary>
    public DateTimeOffset RemovedAt { get; init; } = DateTimeOffset.UtcNow;
}

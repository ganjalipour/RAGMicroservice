namespace VatanAI.Shared.Events.Core;

/// <summary>
/// Event published when a new object (document, image, etc.) is uploaded to storage.
/// </summary>
public record ObjectUploadedEvent
{
    /// <summary>
    /// The ObjectMetadata record ID
    /// </summary>
    public long ObjectMetadataId { get; init; }

    /// <summary>
    /// Business/Tenant ID
    /// </summary>
    public int BusinessId { get; init; }

    /// <summary>
    /// User who uploaded the object (optional)
    /// </summary>
    public int? UserId { get; init; }

    /// <summary>
    /// Storage bucket name (e.g., "documents", "images")
    /// </summary>
    public string Bucket { get; init; } = null!;

    /// <summary>
    /// Storage key/path to the object
    /// </summary>
    public string Key { get; init; } = null!;

    /// <summary>
    /// MIME type of the object
    /// </summary>
    public string? MimeType { get; init; }

    /// <summary>
    /// Name of the integration that owns this object
    /// </summary>
    public string? IntegrationName { get; init; }

    /// <summary>
    /// Optional tag/metadata
    /// </summary>
    public string? Tag { get; init; }

    /// <summary>
    /// When the object was uploaded
    /// </summary>
    public DateTime UploadedAt { get; init; }
}

/// <summary>
/// Event published when an object is deleted from storage.
/// </summary>
public record ObjectDeletedEvent
{
    /// <summary>
    /// The ObjectMetadata record ID
    /// </summary>
    public long ObjectMetadataId { get; init; }

    /// <summary>
    /// Business/Tenant ID
    /// </summary>
    public int BusinessId { get; init; }

    /// <summary>
    /// Storage bucket name
    /// </summary>
    public string Bucket { get; init; } = null!;

    /// <summary>
    /// Storage key/path to the object
    /// </summary>
    public string Key { get; init; } = null!;

    /// <summary>
    /// Name of the integration that owned this object
    /// </summary>
    public string? IntegrationName { get; init; }

    /// <summary>
    /// When the object was deleted
    /// </summary>
    public DateTime DeletedAt { get; init; }
}

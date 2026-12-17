using VatanAI.Shared.Common.VatanAIApplication.Enums;
namespace VatanAI.Shared.Events.Core;

/// <summary>
/// Raised when a new AI document is created for a business. This is used to trigger AI processing, indexing, etc.
/// </summary>
public class BusinessAiDocumentCreatedEvent
{
    public int Id { get; set; }
    public int BusinessId { get; set; }
    public DateTime CreateDate { get; set; }
    /// <summary>
    /// Object's key in the object storage (Private bucket)
    /// </summary>
    public string Key { get; set; }
    public ObjectContentType ContentType { get; set; }
    public string? MimeType { get; set; }
    public string? Title { get; set; }
}

/// <summary>
/// Raised when an existing AI document is updated. This can be used to trigger re-processing, re-indexing, etc.
/// </summary>
public class BusinessAiDocumentUpdatedEvent
{
    public int Id { get; set; }
    public int BusinessId { get; set; }
    public DateTime CreateDate { get; set; }
    /// <summary>
    /// Object's key in the object storage (Private bucket)
    /// </summary>
    public string Key { get; set; }
    public ObjectContentType ContentType { get; set; }
    public string? MimeType { get; set; }
    public string? Title { get; set; }
}

/// <summary>
/// Raised when an AI document is deleted. This can be used to trigger cleanup of related AI data, indexes, etc.
/// </summary>
public class BusinessAiDocumentDeletedEvent
{
    public int Id { get; set; }
    public int BusinessId { get; set; }
}

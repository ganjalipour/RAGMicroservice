using VatanAI.Shared.Common.VatanAIApplication.Enums;
namespace VatanAI.Shared.Events.Core;

/// <summary>
/// Raised when a new public document is created for a business. 
/// </summary>
public class BusinessPublicDocumentCreatedEvent
{
    public int Id { get; set; }
    public int BusinessId { get; set; }
    public DateTime CreateDate { get; set; }
    public bool IsAccessibleByAI { get; set; }

    /// <summary>
    /// Object's key in the object storage (Private bucket)
    /// </summary>
    public string Key { get; set; }

    public ObjectContentType ContentType { get; set; }

    public string? MimeType { get; set; }

    public string? Title { get; set; }
    public string? Description { get; set; }
}

/// <summary>
/// Raised when an existing public document is updated. This can be used to trigger re-processing, re-indexing, etc.
/// </summary>
public class BusinessPublicDocumentUpdatedEvent
{
    public int Id { get; set; }
    public int BusinessId { get; set; }
    public DateTime CreateDate { get; set; }
    public bool IsAccessibleByAI { get; set; }

    /// <summary>
    /// Object's key in the object storage (Private bucket)
    /// </summary>
    public string Key { get; set; }
    public ObjectContentType ContentType { get; set; }
    public string? MimeType { get; set; }
    public string? Title { get; set; }
    public string? Description { get; set; }
}

/// <summary>
/// Raised when an existing public document is deleted. This can be used to trigger cleanup of related data, indexes, etc.
/// </summary>
public class BusinessDocumentDeletedEvent
{
    public int Id { get; set; }
    public int BusinessId { get; set; }
    public BusinessDocumentType Type { get; set; }
    public string ObjectKey { get; set; }

    //public bool IsProcessedByAI { get; set; }
    //public bool IsPublic { get; set; }
    //public string? FileName { get; set; }
    //public string? MimeType { get; set; }
    //public long Size { get; set; }
}

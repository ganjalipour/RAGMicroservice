using VatanAI.Shared.Common.VatanAIApplication.Enums;

namespace VatanAI.Shared.Events.Core;

/// <summary>
/// Event that is published when a business document is uploaded to the system.
/// </summary>
public class BusinessDocumentUploadEvent
{
    public int BusinessId { get; set; }
    public BusinessDocumentType DocumentType { get; set; }
    public bool IsPublic { get; set; }
    public bool IsProcessedByAI { get; set; }
    public string BucketName { get; set; }
    public string ObjectKey { get; set; }
    public string MimeType { get; set; }
    public string? FileName { get; set; }
}
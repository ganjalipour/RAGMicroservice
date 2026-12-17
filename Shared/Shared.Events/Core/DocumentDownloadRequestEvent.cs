using VatanAI.Shared.Common.VatanAIApplication.Enums;

namespace VatanAI.Shared.Events.Core;

/// <summary>
/// A request to download a document from a URL and put it in object store
/// </summary>
public record DocumentDownloadRequestEvent
{
    public int BusinessId { get; set; }
    public string DownloadUrl { get; set; }
    public string DocumentIdentifier { get; set; }
    public BusinessDocumentType DocumentType { get; set; }
    public bool IsProcessedByAI { get; set; }
    public bool IsPublic { get; set; }
    public string? MimeType { get; set; }
    public string? FileName { get; set; }
}

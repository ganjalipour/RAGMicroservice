using VatanAI.Shared.Common.VatanAIApplication.Enums;

namespace VatanAI.Core.PublicApi.Dto;

public class DocumentDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsProcessedByAI { get; set; }
    public bool IsPublic { get; set; }
    public BusinessDocumentType Type { get; set; }
    public string? FileName { get; set; }
    public string? MimeType { get; set; }
    public long Size { get; set; }
}


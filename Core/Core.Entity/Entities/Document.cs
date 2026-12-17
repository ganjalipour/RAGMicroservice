using VatanAI.Shared.Common.VatanAIApplication.Enums;

namespace VatanAI.Core.Entity.Entities;

/// <summary>
/// A business document
/// </summary>
public class Document : AppEntity
{
    public int BusinessId { get; set; }
    public DateTime CreatedAt { get; set; }
    public bool IsProcessedByAI { get; set; }
    public bool IsPublic { get; set; }

    /// <summary>
    /// Object's key in the object storage.
    /// Public documents are placed in "business_public_docs" bucket
    /// Private documents are placed in "business_private_docs" bucket
    /// </summary>
    public string ObjectKey { get; set; }

    public BusinessDocumentType Type { get; set; }

    public string? FileName { get; set; }
    public string? MimeType { get; set; }
    public long Size { get; set; }
    //public bool IsProcessing { get; set; }


    #region Navigation Properties
    public Business Business { get; set; }
    #endregion


    public Document()
    {
    }

    public Document(int businessId)
    {
        CreatedAt = DateTime.UtcNow;
        BusinessId = businessId;
    }

    public Document(int businessId, string objectKey)
    {
        CreatedAt = DateTime.UtcNow;
        BusinessId = businessId;
        ObjectKey = objectKey;
    }
}

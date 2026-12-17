using Microsoft.AspNetCore.Http;
namespace VatanAI.Core.Service.Models;

public class CreateBusinessPublicDocumentModel
{
    public IFormFile File { get; set; }

    [MaxLength(200)]
    public string Title { get; set; }

    [MaxLength(500)]
    public string? Description { get; set; }
    public bool IsAccessibleByAI { get; set; }
}

public class EditBusinessPublicDocumentModel
{
    public int Id { get; set; }
    public string Title { get; set; }
    public string? Description { get; set; }
    public bool IsAccessibleByAI { get; set; }
}

public class CreateBusinessAiDocumentModel
{
    public IFormFile File { get; set; }

    [MaxLength(200)]
    public string Title { get; set; }
}

public class EditBusinessAiDocumentModel
{
    public int Id { get; set; }
    public string Title { get; set; }
}
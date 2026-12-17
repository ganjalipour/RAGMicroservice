
namespace VatanAI.Integration.AI2.Service.DocumentParser;

public interface IDocumentParser
{
    Task<ParsedDocument> ParseAsync(Stream stream);
}

public class ParsedDocument
{
    public List<DocumentSection> Sections { get; set; } = [];
}

public class DocumentSection
{
    public string Title { get; set; } = "";

    public string Text { get; set; } = "";

    public int? PageNumber { get; set; }

    public string? SheetName { get; set; }
}

public class DocumentChunk
{
    public string Text { get; set; } = "";

    public string Title { get; set; } = "";

    public int? PageNumber { get; set; }

    public string? SheetName { get; set; }

    public int ChunkIndex { get; set; }
}
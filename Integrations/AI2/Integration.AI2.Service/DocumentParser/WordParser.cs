
using DocumentFormat.OpenXml.Packaging;
namespace VatanAI.Integration.AI2.Service.DocumentParser;

public class WordParser : IDocumentParser
{
    public Task<ParsedDocument> ParseAsync(Stream stream)
    {
        using var doc = WordprocessingDocument.Open(stream, false);

        var body = doc.MainDocumentPart!.Document!.Body;

        var result = new ParsedDocument();

        result.Sections.Add(new DocumentSection
        {
            Title = "Document",
            Text = body!.InnerText
        });

        return Task.FromResult(result);
    }
}
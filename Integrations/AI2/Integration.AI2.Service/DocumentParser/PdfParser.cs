using UglyToad.PdfPig;
using UglyToad.PdfPig.DocumentLayoutAnalysis.TextExtractor;
namespace VatanAI.Integration.AI2.Service.DocumentParser;

public class PdfParser : IDocumentParser
{
    public Task<ParsedDocument> ParseAsync(Stream stream)
    {
        var result = new ParsedDocument();

        using var pdf = PdfDocument.Open(stream);

        foreach (var page in pdf.GetPages())
        {
            var text = ContentOrderTextExtractor.GetText(page);

            result.Sections.Add(new DocumentSection
            {
                PageNumber = page.Number,
                Title = $"Page {page.Number}",
                Text = text
            });
        }

        return Task.FromResult(result);
    }
}
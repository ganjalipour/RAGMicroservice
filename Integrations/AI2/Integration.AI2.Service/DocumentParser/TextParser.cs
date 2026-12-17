namespace VatanAI.Integration.AI2.Service.DocumentParser;

public class TextParser : IDocumentParser
{
    public async Task<ParsedDocument> ParseAsync(Stream stream)
    {
        using var reader = new StreamReader(stream);

        return new ParsedDocument
        {
            Sections =
            {
                new DocumentSection
                {
                    Title="Text",
                    Text=await reader.ReadToEndAsync()
                }
            }
        };
    }
}
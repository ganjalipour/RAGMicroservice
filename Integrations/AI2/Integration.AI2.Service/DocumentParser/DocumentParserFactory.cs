namespace VatanAI.Integration.AI2.Service.DocumentParser;

public static class DocumentParserFactory
{
    public static IDocumentParser Create(string extension)
    {
        extension = extension.ToLowerInvariant();

        return extension switch
        {
            ".pdf" => new PdfParser(),

            ".docx" => new WordParser(),

            ".xlsx" => new ExcelParser(),

            ".txt" => new TextParser(),

            _ => throw new NotSupportedException(extension)
        };
    }
}
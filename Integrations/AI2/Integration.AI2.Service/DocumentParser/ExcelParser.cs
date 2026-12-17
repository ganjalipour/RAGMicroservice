using ClosedXML.Excel;
using System.Text;
namespace VatanAI.Integration.AI2.Service.DocumentParser;


public class ExcelParser : IDocumentParser
{
    public Task<ParsedDocument> ParseAsync(Stream stream)
    {
        using var workbook = new XLWorkbook(stream);

        var result = new ParsedDocument();

        foreach (var sheet in workbook.Worksheets)
        {
            foreach (var row in sheet.RowsUsed())
            {
                var sb = new StringBuilder();

                foreach (var cell in row.CellsUsed())
                {
                    sb.Append(cell.GetString());
                    sb.Append(" | ");
                }

                result.Sections.Add(new DocumentSection
                {
                    SheetName = sheet.Name,
                    Title = $"Sheet {sheet.Name}",
                    Text = sb.ToString()
                });
            }
        }

        return Task.FromResult(result);
    }
}

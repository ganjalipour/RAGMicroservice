using System.Text;

namespace VatanAI.Integration.AI2.Service.DocumentParser;

public static class ChunkBuilder
{
    public static string Build(DocumentChunk chunk)
    {
        var sb = new StringBuilder();

        if (!string.IsNullOrWhiteSpace(chunk.Title))
            sb.AppendLine($"Section: {chunk.Title}");

        if (chunk.PageNumber.HasValue)
            sb.AppendLine($"Page: {chunk.PageNumber}");

        if (!string.IsNullOrWhiteSpace(chunk.SheetName))
            sb.AppendLine($"Sheet: {chunk.SheetName}");

        sb.AppendLine($"Chunk: {chunk.ChunkIndex}");

        sb.AppendLine();

        sb.AppendLine(chunk.Text);

        return sb.ToString();
    }
}
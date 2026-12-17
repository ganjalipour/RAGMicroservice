namespace VatanAI.Integration.AI2.Service.DocumentParser;

public static class ChunkService
{
    public static IEnumerable<DocumentChunk> Chunk(
        DocumentSection section,
        int maxChunkLength = 800)
    {
        var text = PersianTextNormalizer.Normalize(section.Text);

        var paragraphs =
            Regex.Split(text, @"(\r\n){2,}|\n{2,}");

        int chunkIndex = 1;

        foreach (var paragraph in paragraphs)
        {
            if (string.IsNullOrWhiteSpace(paragraph))
                continue;

            if (paragraph.Length <= maxChunkLength)
            {
                yield return new DocumentChunk
                {
                    ChunkIndex = chunkIndex++,
                    Text = paragraph.Trim(),
                    Title = section.Title,
                    PageNumber = section.PageNumber,
                    SheetName = section.SheetName
                };

                continue;
            }

            var sentences =
                Regex.Split(paragraph, @"(?<=[\.!\؟!?])");

            var current = "";

            foreach (var sentence in sentences)
            {
                if (current.Length + sentence.Length < maxChunkLength)
                {
                    current += sentence + " ";
                }
                else
                {
                    yield return new DocumentChunk
                    {
                        ChunkIndex = chunkIndex++,
                        Text = current.Trim(),
                        Title = section.Title,
                        PageNumber = section.PageNumber,
                        SheetName = section.SheetName
                    };

                    current = sentence;
                }
            }

            if (!string.IsNullOrWhiteSpace(current))
            {
                yield return new DocumentChunk
                {
                    ChunkIndex = chunkIndex++,
                    Text = current.Trim(),
                    Title = section.Title,
                    PageNumber = section.PageNumber,
                    SheetName = section.SheetName
                };
            }
        }
    }
}
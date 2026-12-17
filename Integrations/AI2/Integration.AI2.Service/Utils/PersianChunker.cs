
namespace VatanAI.Integration.AI2.Service.Utils;

public static class PersianChunker
{
    public static List<string> Chunk(
        string text,
        int maxChunkLength = 500)
    {
        text =
            PersianTextNormalizer.Normalize(text);

        var sentences =
            Regex.Split(
                text,
                @"(?<=[\.!\؟\!])");

        var chunks = new List<string>();

        var current = "";

        foreach (var sentence in sentences)
        {
            if (
                current.Length +
                sentence.Length
                < maxChunkLength)
            {
                current += sentence + " ";
            }
            else
            {
                if (!string.IsNullOrWhiteSpace(current))
                    chunks.Add(current.Trim());

                current = sentence;
            }
        }

        if (!string.IsNullOrWhiteSpace(current))
            chunks.Add(current.Trim());

        return chunks;
    }
}
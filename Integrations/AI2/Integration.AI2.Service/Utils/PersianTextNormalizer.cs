

namespace VatanAI.Integration.AI2.Service.Utils;

public static class PersianTextNormalizer
{
    public static string Normalize(
        string text)
    {
        if (string.IsNullOrWhiteSpace(text))
            return "";

        text = text
            .Replace("ي", "ی")
            .Replace("ك", "ک")
            .Replace("\u200c", " ");

        text = Regex.Replace(
            text,
            @"\s+",
            " ");

        return text.Trim();
    }
}

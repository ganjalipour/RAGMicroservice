namespace VatanAI.Core.Common.Text;

public static class StringExtensions
{
    public static string Cut(this string str, int maxLength, string suffix = "")
    {
        if (string.IsNullOrEmpty(str) || str.Length <= maxLength)
            return str;

        return str.Substring(0, maxLength) + suffix;
    }

    public static string EncodeToBase64(this string text)
    {
        var bytes = System.Text.Encoding.UTF8.GetBytes(text);
        return Convert.ToBase64String(bytes);
    }

    public static string DecodeFromBase64(this string base64EncodedString)
    {
        var base64EncodedBytes = System.Convert.FromBase64String(base64EncodedString);
        return System.Text.Encoding.UTF8.GetString(base64EncodedBytes);
    }

    public static bool TryDecodeFromBase64(this string base64EncodedString, out string? decodedString)
    {
        try
        {
            var bytes = System.Convert.FromBase64String(base64EncodedString);
            decodedString = Encoding.UTF8.GetString(bytes);
            return true;
        }
        catch
        {
            decodedString = null;
            return false;
        }
    }


    public static string AppendTrailingSlash(this string text)
    {

        return text.EndsWith("/") ? text : text + "/";
    }

}

namespace VatanAI.Core.Common.URI;

public static class UriUtils
{
    public static string BuildQueryString(Dictionary<string, object?> parameters)
    {
        var sb = new StringBuilder();
        foreach (var parameter in parameters)
        {
            if (parameter.Value != null)
            {
                var value = Uri.EscapeDataString(parameter.Value!.ToString());
                sb.Append($"{parameter.Key}={value}&");
            }

        }
        return sb.ToString().TrimEnd('&');
    }
}
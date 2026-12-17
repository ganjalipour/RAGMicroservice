namespace VatanAI.Common.Text;

public static class StringBuilderExtensions
{
    public static void AppendLineIfNotNull(this StringBuilder sb, string? value, Func<string, string> stringBuilder)
    {
        if (string.IsNullOrEmpty(value))
            return;

        sb.AppendLine(stringBuilder(value));
    }
}

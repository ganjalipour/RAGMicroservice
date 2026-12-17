namespace VatanAI.Core.Common.Text;

public static class BooleanExtensions
{
    public static string ToYesNo(this bool value)
    {
        return value ? "بله" : "خیر";
    }
}

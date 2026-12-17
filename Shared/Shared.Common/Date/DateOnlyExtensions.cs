using System.Globalization;
namespace VatanAI.Core.Common.Date;

public static class DateOnlyExtensions
{
    public static (int year, int month, int day) ToPersian(this DateOnly date)
    {
        var pc = new PersianCalendar();
        var d = date.ToDateTime(new(0, 0, 0));
        return (pc.GetYear(d), pc.GetMonth(d), pc.GetDayOfMonth(d));
    }
}

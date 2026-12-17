using System.Globalization;

namespace VatanAI.Core.Common.Date;

public static class DateTimeUtils
{
    public static DateTime FromJalali(int year, int month, int day)
    {
        PersianCalendar pc = new PersianCalendar();
        return new DateTime(year, month, day, pc);
    }

    public static DateTime TehranNow
    {
        get
        {
            return TimeZoneInfo.ConvertTimeFromUtc(DateTime.UtcNow, TimeZoneUtils.GetTehranTimeZone());
        }
    }

    public static string GetMonthName(int month)
    {
        return month switch
        {
            1 => "فررودين",
            2 => "ارديبهشت",
            3 => "خرداد",
            4 => "تير",
            5 => "مرداد",
            6 => "شهريور",
            7 => "مهر",
            8 => "آبان",
            9 => "آذر",
            10 => "دي",
            11 => "بهمن",
            12 => "اسفند",
            _ => throw new Exception(),
        };
    }
}

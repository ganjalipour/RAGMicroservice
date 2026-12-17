using System.Globalization;
namespace VatanAI.Core.Common.Date;

public static class DateTimeExtensions
{
    public static DateTime ToDateTime(this long unixTimeMilliseconds)
    {
        return DateTimeOffset.FromUnixTimeMilliseconds(unixTimeMilliseconds).DateTime;
    }

    public static (int year, int month, int day) ToJalali(this DateTime date)
    {
        PersianCalendar pc = new PersianCalendar();
        return (pc.GetYear(date), pc.GetMonth(date), pc.GetDayOfMonth(date));
    }

    public static long ToLong(this DateTime date)
    {
        return new DateTimeOffset(date).ToUnixTimeMilliseconds();
    }

    public static string ToPersianDateString(this DateTime date, DateDisplayFormat format = DateDisplayFormat.DateTime,
        string dateSeperator = "/", string timeSeperator = ":", string dateTimeSeperator = " ")
    {
        PersianCalendar pc = new PersianCalendar();
        var localDate = date.ToLocalTime();
        var (year, month, day) = localDate.ToJalali();
        switch (format)
        {
            case DateDisplayFormat.Date:
                return @$"{year}{dateSeperator}{month}{dateSeperator}{day}";
            case DateDisplayFormat.DateTime:
                return @$"{year}{dateSeperator}{month}{dateSeperator}{day}{dateTimeSeperator}{localDate.Hour.ToString("00")}{timeSeperator}{localDate.Minute.ToString("00")}";
            default:
                throw new NotSupportedException();
        }
    }

    public static string ToPersianDateString(this DateTime? date, DateDisplayFormat format = DateDisplayFormat.DateTime)
    {
        if (date == null) return string.Empty;
        return ToPersianDateString(date.Value, format);
    }

    public static DateTime Add(this DateTime dateTime, TimeUnit unit, int amount)
    {
        switch (unit)
        {
            case TimeUnit.Year:
                return dateTime.AddYears(amount);
            case TimeUnit.Month:
                return dateTime.AddMonths(amount);
            case TimeUnit.Day:
                return dateTime.AddDays(amount);
            case TimeUnit.Hour:
                return dateTime.AddHours(amount);
            case TimeUnit.Minute:
                return dateTime.AddMinutes(amount);
            case TimeUnit.Second:
                return dateTime.AddSeconds(amount);
            default:
                throw new ArgumentException();
        }
    }

    public static DateTime ToTehranTimeZone(this DateTime dateTime)
    {
        return TimeZoneInfo.ConvertTimeFromUtc(dateTime.ToUniversalTime(), TimeZoneUtils.GetTehranTimeZone());
    }
}

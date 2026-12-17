namespace VatanAI.Core.Common.Date;

public static class TimeZoneUtils
{
    public static TimeZoneInfo GetTehranTimeZone()
    {
        return TimeZoneInfo.CreateCustomTimeZone("Iran/Tehran", new TimeSpan(3, 30, 0), "Iran/Tehran", "Iran/Tehran");
    }
}

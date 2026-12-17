namespace VatanAI.Shared.Common.Date;

public static class TimeOnlyExtensions
{
    public static long ToLong(this TimeOnly value)
        => value.Ticks;

    public static TimeOnly ToTimeOnly(this long value)
        => new(value);

    public static long? ToLong(this TimeOnly? value)
        => value?.Ticks;

    public static TimeOnly? ToTimeOnly(this long? value)
        => value is null ? null : new TimeOnly(value.Value);
}
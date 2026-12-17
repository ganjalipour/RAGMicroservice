namespace VatanAI.Shared.Common.ObjectMapping;

using AutoMapper;
using VatanAI.Shared.Common.Date;


public sealed class TimeOnlyToLongConverter : ITypeConverter<TimeOnly, long>
{
    public long Convert(TimeOnly source, long destination, ResolutionContext context)
        => source.ToLong();
}

public sealed class LongToTimeOnlyConverter : ITypeConverter<long, TimeOnly>
{
    public TimeOnly Convert(long source, TimeOnly destination, ResolutionContext context)
        => source.ToTimeOnly();
}

public sealed class NullableTimeOnlyToNullableLongConverter : ITypeConverter<TimeOnly?, long?>
{
    public long? Convert(TimeOnly? source, long? destination, ResolutionContext context)
        => source.ToLong();
}

public sealed class NullableLongToNullableTimeOnlyConverter : ITypeConverter<long?, TimeOnly?>
{
    public TimeOnly? Convert(long? source, TimeOnly? destination, ResolutionContext context)
        => source.ToTimeOnly();
}
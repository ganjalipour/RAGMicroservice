namespace VatanAI.Shared.Common.ObjectMapping;

public class CommonMappingProfile : Profile
{
    public CommonMappingProfile()
    {
        CreateMap<TimeOnly, long>()
            .ConvertUsing<TimeOnlyToLongConverter>();

        CreateMap<long, TimeOnly>()
            .ConvertUsing<LongToTimeOnlyConverter>();

        CreateMap<TimeOnly?, long?>()
            .ConvertUsing<NullableTimeOnlyToNullableLongConverter>();

        CreateMap<long?, TimeOnly?>()
            .ConvertUsing<NullableLongToNullableTimeOnlyConverter>();



    }
}
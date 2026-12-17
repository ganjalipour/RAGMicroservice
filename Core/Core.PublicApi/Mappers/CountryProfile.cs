namespace VatanAI.Core.PublicApi.Mappers;

public class CountryProfile : Profile
{
    public CountryProfile()
    {
        CreateMap<Country, CountryDto>();
        CreateMap<Country, CountryShortDto>();
    }
}

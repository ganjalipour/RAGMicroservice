namespace VatanAI.Core.PublicApi.Mappers;

public class CityProfile : Profile
{
    public CityProfile()
    {
        CreateMap<City, CityDto>();
        CreateMap<City, CityShortDto>();
    }
}

namespace VatanAI.Core.PublicApi.Mappers;

public class IntegrationInstanceProfile : Profile
{
    public IntegrationInstanceProfile()
    {
        CreateMap<IntegrationInstance, IntegrationInstanceDto>();
    }
}

namespace VatanAI.Integrations.Commerce.PublicApi.Mappers;

public class ServiceMapper : Profile
{
    public ServiceMapper()
    {
        CreateMap<Integrations.Commerce.Entity.Entities.Service, ServiceDto>();
    }
}

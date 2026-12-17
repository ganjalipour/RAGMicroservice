namespace VatanAI.Core.Service.Mappers;

public class ServiceProfile : Profile
{
    public ServiceProfile()
    {
        CreateMap<ServiceCreateModel, Integrations.Commerce.Entity.Entities.Service>();
        CreateMap<ServiceEditModel, Integrations.Commerce.Entity.Entities.Service>();
    }
}

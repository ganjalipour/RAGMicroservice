namespace VatanAI.Integrations.Commerce.PublicApi.Mappers;

public class ServiceCategoryMapper : Profile
{
    public ServiceCategoryMapper()
    {
        CreateMap<ServiceCategory, ServiceCategoryDto>();
    }
}

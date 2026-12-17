
using VatanAI.Integration.Bale.Common.Entities;

namespace Integration.Bale.PublicApi.Mappers;

public class BaleIntegrationConfigurationProfile : Profile
{
    public BaleIntegrationConfigurationProfile()
    {
        CreateMap<BusinessConfiguration, BusinessConfigurationDto>();
    }
}

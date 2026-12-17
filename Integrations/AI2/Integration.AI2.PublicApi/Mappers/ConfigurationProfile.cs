namespace VatanAI.Integrations.AI2.PublicApi.Mappers;

public class ConfigurationProfile : Profile
{
    public ConfigurationProfile()
    {
        CreateMap<BusinessAIConfiguration, ConfigurationDto>();
    }
}


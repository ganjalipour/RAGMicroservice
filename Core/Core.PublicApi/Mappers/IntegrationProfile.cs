namespace VatanAI.Core.PublicApi.Mappers;

public class IntegrationProfile : Profile
{
    public IntegrationProfile()
    {
        // Entity to Dto
        CreateMap<Integration, IntegrationDto>();
        CreateMap<Integration, IntegrationAdminDto>();

        // Dto to Entity
        CreateMap<IntegrationUpdateDto, Integration>();
    }
}

namespace VatanAI.Core.InternalApi.Mappers;

public class IntegrationInstanceProfile : Profile
{
    public IntegrationInstanceProfile()
    {
        // GRPC Models (DTO) ==> Service Models
        //CreateMap<VatanAI.Shared.Grpc.Core.CreateInstanceRequest, PaymentSuccessfulEvent>();

        // Service Models ==> GRPC Models (DTO)

    }
}


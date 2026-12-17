namespace VatanAI.Core.PublicApi.Mappers;

internal class OperationCostMapper : Profile
{
    public OperationCostMapper()
    {
        CreateMap<OperationCost, OperationCostDto>();
    }
}

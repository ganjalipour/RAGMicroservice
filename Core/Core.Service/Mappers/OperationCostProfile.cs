using VatanAI.Core.Service.Models;

namespace VatanAI.Billing.Service.Mapping;

public class OperationCostProfile : Profile
{
    public OperationCostProfile()
    {
        CreateMap<OperationCostUpdateModel, OperationCost>();
    }
}

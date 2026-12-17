using VatanAI.Core.Service.Models;

namespace VatanAI.Billing.Service.Mapping;

public class PlanProfile : Profile
{
    public PlanProfile()
    {
        CreateMap<PlanUpdateModel, Plan>();
    }
}

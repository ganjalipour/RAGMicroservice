namespace VatanAI.Core.PublicApi.Mappers;

internal class PlanMapper : Profile
{
    public PlanMapper()
    {
        CreateMap<Plan, PlanDto>();
    }
}
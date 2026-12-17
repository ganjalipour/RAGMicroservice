namespace VatanAI.Core.PublicApi.Mappers;

internal class SubscriptionMapper : Profile
{
    public SubscriptionMapper()
    {
        CreateMap<Subscription, SubscriptionDto>()
            .ForMember(x => x.PlanName, opt => opt.MapFrom(src => src.Plan.Name));

        CreateMap<Subscription, SubscriptionForAdminDto>();
    }
}

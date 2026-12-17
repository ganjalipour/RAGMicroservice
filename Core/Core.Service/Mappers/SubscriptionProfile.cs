using VatanAI.Core.Service.Models;
namespace VatanAI.Billing.Service.Mapping;

public class SubscriptionProfile : Profile
{
    public SubscriptionProfile()
    {
        // Model to Event
        CreateMap<SubscriptionUpdateModel, Subscription>();

        // Entity to Event
        CreateMap<Subscription, SubscriptionExpiredEvent>();
        CreateMap<Subscription, SubscriptionLowCreditEvent>();
    }
}

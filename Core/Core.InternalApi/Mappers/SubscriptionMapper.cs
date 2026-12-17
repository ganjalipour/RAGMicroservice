namespace VatanAI.Billing.InternalApi.Mappers;

using VatanAI.Core.Entity.Entities;
using VatanAI.Shared.Grpc.Core.Common.Messages;

internal class SubscriptionMapper : Profile
{
    public SubscriptionMapper()
    {
        CreateMap<Subscription, SubscriptionMessage>();
    }
}

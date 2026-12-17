using MassTransit;
using VatanAI.Shared.Events.Core;
namespace VatanAI.Integration.Email.MessageBroker.Consumers;

public class SubscriptionExpiredEventConsumer() : IConsumer<SubscriptionExpiredEvent>
{
    public async Task Consume(ConsumeContext<SubscriptionExpiredEvent> context)
    {
    }
}

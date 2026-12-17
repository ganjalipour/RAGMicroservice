using MassTransit;
using VatanAI.Shared.Events.Core;
namespace VatanAI.Integration.Email.MessageBroker.Consumers;

public class SubscriptionLowTokenEventConsumer() : IConsumer<SubscriptionLowCreditEvent>
{
    public async Task Consume(ConsumeContext<SubscriptionLowCreditEvent> context)
    {
    }
}

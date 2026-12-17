namespace VatanAI.Integration.Telegram.MessageBroker.Consumers;

public class BusinessSetupCompletedConsumer : IConsumer<BusinessSetupCompletedEvent>
{
    public Task Consume(ConsumeContext<BusinessSetupCompletedEvent> context)
    {
        return Task.CompletedTask;
    }
}

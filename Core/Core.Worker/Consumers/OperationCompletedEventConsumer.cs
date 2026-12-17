namespace VatanAI.Core.Worker.Consumers;

using MassTransit;
using VatanAI.Shared.Events.Core;

/// <summary>
/// Listens to billable operations and deduct used tokens from the subscription
/// </summary>
public class OperationCompletedEventConsumer(CoreDbContext dbContext) : IConsumer<OperationCompletedEvent>
{
    public async Task Consume(ConsumeContext<OperationCompletedEvent> context)
    {
        var message = context.Message;
        var subscription = await dbContext.Subscriptions.SingleAsync(x => x.BusinessId == message.BusinessId);
        var operationCost = await dbContext.OperationCosts.SingleAsync(x => x.Type == message.OperationType);

        var tokenUsage = operationCost.TokenUsage * message.Quantity;
        var RemainedPercentageBefore = subscription.RemainedPercentage;
        subscription.UsedTokens += tokenUsage;
        var RemainedPercentageAfter = subscription.RemainedPercentage;
        await dbContext.SaveChangesAsync();


        await PublishWarningsAsync(context, subscription, RemainedPercentageBefore, RemainedPercentageAfter);

    }

    /// <summary>
    ///  Publish events when subscription remained credit percentage PASSES the threshold.
    ///  We should publish these event only once!
    /// </summary>
    private static async Task PublishWarningsAsync(
        ConsumeContext<OperationCompletedEvent> context, Subscription subscription, decimal remainedBefore, decimal remainedAfter)
    {
        const decimal lowCreditThreshold = 20; // 20%

        if (remainedBefore >= lowCreditThreshold && remainedAfter < lowCreditThreshold)
        {
            var lowTokenEvent = new SubscriptionLowCreditEvent(subscription.BusinessId, subscription.RemainedTokens);
            await context.Publish(lowTokenEvent);
        }

        if (remainedBefore > 0 && remainedAfter <= 0)
        {
            var expireEvent = new SubscriptionExpiredEvent(subscription.BusinessId);
            await context.Publish(expireEvent);
        }
    }
}

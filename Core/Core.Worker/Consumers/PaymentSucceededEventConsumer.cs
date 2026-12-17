using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;
using VatanAI.Shared.Events.Core;
using VatanAI.Shared.Events.Payment;
namespace VatanAI.Core.Worker.Consumers;

/// <summary>
/// Listens to successful payments and process them (charge wallet, renew subscription, etc.)
/// </summary>
internal class PaymentSucceededEventConsumer(CoreDbContext dbContext) : IConsumer<PaymentSucceededEvent>
{
    public async Task Consume(ConsumeContext<PaymentSucceededEvent> context)
    {
        var message = context.Message;
        var payment = await dbContext.Payments
            .SingleOrDefaultAsync(x => x.BusinessId == message.BusinessId && x.TrackingCode == message.TrackingCode);

        if (payment != null)
        {
            // Payment is already processed, ignore the message.
            return;
        }

        payment = new Payment()
        {
            BusinessId = message.BusinessId,
            BusinessMemberId = message.BusinessMemberId,
            InvoiceId = message.InvoiceId,
            TrackingCode = message.TrackingCode,
            IpgTrackingCode = message.IpgTrackingCode,
            Status = OnlinePaymentStatus.Succeeded,
            Date = message.Date,
            Ipg = message.Ipg,
            Amount = message.Amount,
            Purpose = message.Purpose,
            PlanKey = message.PlanKey,
            SecurityToken = message.SecurityToken,
        };

        dbContext.Payments.Add(payment);

        // Charge wallet
        var wallet = await dbContext.Wallets.SingleAsync(x => x.BusinessId == message.BusinessId);
        wallet.Credit(message.Amount, "شارژ کیف پول (پرداخت آنلاین)");

        // Process the payment
        await ProcessPaymentAsync(message, wallet, context);
    }


    private async Task ProcessPaymentAsync(PaymentSucceededEvent message, Wallet wallet, ConsumeContext<PaymentSucceededEvent> context)
    {
        switch (message.Purpose)
        {
            case PaymentPurpose.PurchaseSubscription:
                wallet.Debit(message.Amount, "خرید اشتراک");
                var plan = await dbContext.Plans.SingleAsync(x => x.Key == message.PlanKey);
                var subscription = await dbContext.Subscriptions.SingleAsync(x => x.BusinessId == message.BusinessId);
                subscription.ReNew(plan);
                await dbContext.SaveChangesAsync();

                var renewEvent = new SubscriptionRenewedEvent(message.BusinessId, plan.Key, subscription.EndAt);
                await context.Publish(renewEvent);
                break;

            case PaymentPurpose.ChargeWallet:
            default:
                // Nothing to do, wallet is already charged
                break;
        }
    }
}
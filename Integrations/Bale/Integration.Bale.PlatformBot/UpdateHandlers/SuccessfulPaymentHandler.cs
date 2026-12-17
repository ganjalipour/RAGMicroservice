namespace VatanAI.Integration.Bale.PlatformBot.UpdateHandlers;

using System.Text;
using Telegram.Bot;
using Telegram.Bot.Types.Payments;
using VatanAI.Integration.Bale.Common.Data;
using VatanAI.Integration.Bale.Common.Service;
using VatanAI.Integration.Bale.PlatformBot.Common;
using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;
using VatanAI.Shared.Events.Payment;

[AutoRegister("UpdateHandler[Message.SuccessfulPayment]", ServiceInterface = typeof(UpdateHandler))]
public class SuccessfulPaymentHandler(
    BaleDbContext db, 
    IPublishEndpoint publishEndpoint,
    ILogger<SuccessfulPaymentHandler> logger,
    BaleInvoiceService baleInvoiceService) 
    : PlatformBotUpdateHandler
{
    public override async Task HandleAsync()
    {
        var message = Context.Update.Message!.SuccessfulPayment!;

        var (trackingCode, planKey, invoiceCreateDate) = baleInvoiceService.DecodePayload(message.InvoicePayload);
        var baleUserId = Context.MessageFromId;
        var chat = await db.PlatformBotChats.SingleAsync(x => x.BaleUserId == baleUserId);

        var successEvent = new PaymentSucceededEvent()
        {
            Ipg = Ipg.BaleMessenger,
            BusinessId = chat.BusinessId!.Value,
            BusinessMemberId = chat.BusinessMemberId!.Value,
            Amount = message.TotalAmount,
            Purpose = PaymentPurpose.PurchaseSubscription,
            PlanKey = planKey,
            TrackingCode = trackingCode,
            IpgTrackingCode = message.TelegramPaymentChargeId,
            Date = DateTime.UtcNow,
            InvoiceId = null,
            SecurityToken = null,
        };

        await publishEndpoint.Publish(successEvent);

        var text = new StringBuilder();
        text.AppendLine("پرداخت با موفقیت انجام شد.");
        text.AppendLine("کد رهگیری پرداخت: " + trackingCode);
        await Context.PlatformBot.SendMessage(Context.ChatId!.Value, text.ToString());

        logger.LogInformation(
            "SuccessfulPayment in Bale. BusinessID: {BusinessID}, TotalAmount: {TotalAmount}, TrackingCode: {TrackingCode}",
            chat.BusinessId!.Value,
            message.TotalAmount,
            message.TelegramPaymentChargeId);
    }
}

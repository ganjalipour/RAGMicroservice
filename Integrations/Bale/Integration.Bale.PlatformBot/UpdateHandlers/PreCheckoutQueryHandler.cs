namespace VatanAI.Integration.Bale.PlatformBot.UpdateHandlers;

using Telegram.Bot;
using VatanAI.Integration.Bale.Common.Data;
using VatanAI.Integration.Bale.Common.Service;
using VatanAI.Integration.Bale.PlatformBot.Common;
using VatanAI.Shared.Grpc.Core;


/// <summary>
/// PreCheckout handler is called only for payments that are done via the bot, not mini app.
/// </summary>
[AutoRegister("UpdateHandler[PreCheckoutQuery]", ServiceInterface = typeof(UpdateHandler))]
public class PreCheckoutQueryHandler(
    BaleDbContext dbContext,
    BaleInvoiceService baleInvoiceService,
    BusinessGrpcService.BusinessGrpcServiceClient businessGrpcService,
    ILogger<PreCheckoutQueryHandler> logger)
    : PlatformBotUpdateHandler
{
    public override async Task HandleAsync()
    {
        var preCheckoutQuery = Context.Update.PreCheckoutQuery!;
        var (trackingCode, planKey, invoiceCreateDate) = baleInvoiceService.DecodePayload(preCheckoutQuery.InvoicePayload);
        var yesterday = DateTime.UtcNow.AddDays(-1);

        if (invoiceCreateDate < yesterday)
        {
            var errorMessage = "این صورتحساب منقضی شده است. لطفا مجددا از طریق پنل مدیریت ربات، خرید را تکرار نمایید.";
            _ = Context.PlatformBot.AnswerPreCheckoutQuery(preCheckoutQuery.Id, errorMessage);
            return;
        }

        var chat = await dbContext.PlatformBotChats.SingleAsync(x => x.BaleUserId == preCheckoutQuery.From.Id);
        var business = await businessGrpcService.GetBusinessAsync(new() { BusinessId = chat.BusinessId!.Value });

        logger.LogInformation(
            "PreCheckoutQuery in Bale. PreCheckoutId: {PreCheckoutId}, BusinessID: {BusinessID}, BusinessName: {BusinessName}, TotalAmount: {TotalAmount}",
            preCheckoutQuery.Id,
            business.Id,
            business.Name,
            preCheckoutQuery.TotalAmount);

        await Context.PlatformBot.AnswerPreCheckoutQuery(preCheckoutQuery.Id);
    }
}

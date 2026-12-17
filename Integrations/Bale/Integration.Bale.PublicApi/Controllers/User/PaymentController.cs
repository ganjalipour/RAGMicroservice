namespace Integration.Bale.PublicApi.Controllers.user;

using System.Text;
using Telegram.Bot;
using Telegram.Bot.Types.Payments;
using VatanAI.Integration.Bale.Common.Service;
using VatanAI.Shared.Common.VatanAIApplication.Mvc;
using VatanAI.Shared.Grpc.Core.Plan;

[ApiController]
[Route("integrations/bale/api/user/payment")]
public class PaymentController(
    TelegramBotClient platformBot,
    PlatformBotChatService platformBotChatService,
    BaleInvoiceService baleInvoiceService,
    IConfiguration configuration,
    IWebHostEnvironment environment,
    ILogger<PaymentController> logger,
    PlanGrpcService.PlanGrpcServiceClient planGrpcService
    ) : AppControllerBase
{
    [HttpPost("sendinvoice")]
    public async Task<SendInvoiceResultDto> SendInvoiceAsync(SendInvoiceDto dto)
    {
        var chat = await platformBotChatService.SingleAsync(x => x.BusinessMemberId == BusinessMember.BusinessMemberId);

        var plan = await planGrpcService.GetPlanAsync(new() { PlanKey = (int)dto.PlanKey });

        var prices = new LabeledPrice[]
        {
            new()
            {
                Amount = environment.IsDevelopment() ? 50_000 : plan.Price,
                Label = $"اشتراک {plan.Name}، یک ماهه"
            }
        };

        var paymentTrackingId = Ulid.NewUlid().ToString();
        var providerToken = configuration["Bots:PlatformBot:WalletToken"];
        var title = $"خرید اشتراک {plan.Name}";
        var description = new StringBuilder();
        description.AppendLine("");
        description.AppendLine($"مدت بسته:  یک ماهه");
        description.AppendLine($"شناسه پرداخت:  {paymentTrackingId}");
        var payload = baleInvoiceService.CreatePayload(paymentTrackingId, dto.PlanKey, DateTime.UtcNow); // $"{planKey}#{DateTime.UtcNow.ToUnixTime()}#{paymentTrackingId}";
        var currency = "IRR";

        var openInvoiceInMiniApp = bool.Parse(configuration["Bots:PlatformBot:OpenInvoiceInMiniApp"]);

        if (openInvoiceInMiniApp)
        {
            var url = await platformBot.CreateInvoiceLink(title, description.ToString(), payload, currency, prices, providerToken);
            return new SendInvoiceResultDto { Url = url };
        }
        else
        {
            // Send invoice in PlatformBot
            await platformBot.SendInvoice(chat.ChatId, title, description.ToString(), payload, currency, prices, providerToken);
            return new();
        }
    }

}
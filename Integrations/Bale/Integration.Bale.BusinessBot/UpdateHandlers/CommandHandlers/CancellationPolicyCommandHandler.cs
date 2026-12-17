using Dot0.TelegramBot;
using Telegram.Bot.Types.ReplyMarkups;
using VatanAI.Shared.Common.Telegram;
using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;
using VatanAI.Shared.Grpc.Core;

namespace Integration.Bale.BusinessBot.UpdateHandlers.CommandHandlers;

[AutoRegister("UpdateHandler[/cancellation_policy]", ServiceInterface = typeof(UpdateHandler))]
public class CancellationPolicyCommandHandler(BusinessGrpcService.BusinessGrpcServiceClient businessGrpcService)
    : BusinessBotUpdateHandler
{
    public override async Task HandleAsync()
    {
        var sb = new StringBuilder();
        var biz = await businessGrpcService.GetBusinessWithAllDataItemsAsync(new() { BusinessId = Context.BusinessId });

        var policy = biz.BusinessDataItems.SingleOrDefault(x => x.Type == (int)BusinessDataItemType.CancellationPolicy)?.Value;

        if (string.IsNullOrEmpty(policy))
        {
            sb.AppendLine("جهت اطلاع از قوانین لغو سفارش تماس بگیرید.");
        }
        else
        {
            sb.AppendLine($"*قوانین لغو سفارش *");
            sb.AppendLine("");
            sb.AppendLine($"{policy}");
        }

        await Context.BusinessBot.AnswerCallbackQuery(Context.Update.CallbackQuery!.Id);
        await Context.BusinessBot.EditMessageText(
            chatId: Context.Update.GetChatId(),
            messageId: Context.Update.CallbackQuery!.Message!.MessageId,
            text: sb.ToString(),
            replyMarkup: new InlineKeyboardButton[][] {
                [
                    new("بازگشت")
                    {
                        CallbackData = new Command("/start").Serialize(),
                    }
                ]
        });
    }
}

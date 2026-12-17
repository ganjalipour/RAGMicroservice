using Dot0.TelegramBot;
using Telegram.Bot.Types.ReplyMarkups;
using VatanAI.Shared.Common.Telegram;
using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;
using VatanAI.Shared.Grpc.Core;

namespace Integration.Bale.BusinessBot.UpdateHandlers.CommandHandlers;

[AutoRegister("UpdateHandler[/terms]", ServiceInterface = typeof(UpdateHandler))]
public class TermsAndConditionsCommandHandler(BusinessGrpcService.BusinessGrpcServiceClient businessGrpcService)
    : BusinessBotUpdateHandler
{
    public override async Task HandleAsync()
    {
        var sb = new StringBuilder();
        var biz = await businessGrpcService.GetBusinessWithAllDataItemsAsync(new() { BusinessId = Context.BusinessId });

        var terms = biz.BusinessDataItems.SingleOrDefault(x => x.Type == (int)BusinessDataItemType.TermsAndConditions)?.Value;

        if (string.IsNullOrEmpty(terms))
        {
            sb.AppendLine("جهت اطلاع دقیق از قوانین و مقررات، تماس بگیرید.");
        }
        else
        {
            sb.AppendLine($"*قوانین و مقررات*");
            sb.AppendLine("");
            sb.AppendLine($"{terms}");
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

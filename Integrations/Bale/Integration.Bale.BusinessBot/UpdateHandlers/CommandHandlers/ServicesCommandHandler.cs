using Dot0.TelegramBot;
using Telegram.Bot.Types.ReplyMarkups;
using VatanAI.Shared.Common.Telegram;
using VatanAI.Shared.Common.VatanAIApplication.Enums;
using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;
using VatanAI.Shared.Grpc.Core;

namespace Integration.Bale.BusinessBot.UpdateHandlers.CommandHandlers;

[AutoRegister("UpdateHandler[/services]", ServiceInterface = typeof(UpdateHandler))]
public class ServicesCommandHandler(BusinessGrpcService.BusinessGrpcServiceClient businessGrpcService)
    : BusinessBotUpdateHandler
{
    public override async Task HandleAsync()
    {
        var sb = new StringBuilder();
        var biz = await businessGrpcService.GetBusinessWithAllDataItemsAsync(new() { BusinessId = Context.BusinessId });

        var servies = biz.BusinessDataItems.SingleOrDefault(x => x.Type == (int)BusinessDataItemType.Services)?.Value;

        if (string.IsNullOrEmpty(servies))
        {
            sb.AppendLine("جهت دریافت لیست خدمات، تماس بگیرید.");
        }
        else
        {
            sb.AppendLine($"*خدمات*");
            sb.AppendLine("");
            sb.AppendLine($"{servies}");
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

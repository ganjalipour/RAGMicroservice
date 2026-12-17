using Dot0.TelegramBot;
using Telegram.Bot.Types.ReplyMarkups;
using VatanAI.Shared.Common.Telegram;
using VatanAI.Shared.Common.VatanAIApplication.Enums;
using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;
using VatanAI.Shared.Grpc.Core;

namespace Integration.Bale.BusinessBot.UpdateHandlers.CommandHandlers;

[AutoRegister("UpdateHandler[/products]", ServiceInterface = typeof(UpdateHandler))]
public class ProductsCommandHandler(BusinessGrpcService.BusinessGrpcServiceClient businessGrpcService)
    : BusinessBotUpdateHandler
{
    public override async Task HandleAsync()
    {
        var sb = new StringBuilder();
        var biz = await businessGrpcService.GetBusinessWithAllDataItemsAsync(new() { BusinessId = Context.BusinessId });

        var Products = biz.BusinessDataItems.SingleOrDefault(x => x.Type == (int)BusinessDataItemType.Products)?.Value;

        if (string.IsNullOrEmpty(Products))
        {
            sb.AppendLine("جهت دریافت لیست محصولات، تماس بگیرید.");
        }
        else
        {
            sb.AppendLine($"*کالا و محصولات*");
            sb.AppendLine("");
            sb.AppendLine($"{Products}");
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

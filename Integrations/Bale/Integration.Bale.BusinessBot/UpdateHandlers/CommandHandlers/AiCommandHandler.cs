using Telegram.Bot.Types.ReplyMarkups;
using VatanAI.Shared.Common.Telegram;
using VatanAI.Shared.Grpc.Core;

namespace Integration.Bale.BusinessBot.UpdateHandlers.CommandHandlers;

[AutoRegister("UpdateHandler[/ai]", ServiceInterface = typeof(UpdateHandler))]
public class AiCommandHandler(BusinessGrpcService.BusinessGrpcServiceClient businessGrpcService)
    : BusinessBotUpdateHandler
{
    public override async Task HandleAsync()
    {
        var sb = new StringBuilder();

        await Context.BusinessBot.AnswerCallbackQuery(Context.Update.CallbackQuery!.Id);

        sb.AppendLine("✨ *سلام، خوش آمدید!*");
        sb.AppendLine("اگر سوالی دارید لطفا همینجا بنویسید.");
        
        await Context.BusinessBot.SendMessage(
            chatId: Context.Update.GetChatId(),
            text: sb.ToString(),
            replyMarkup: new ForceReplyMarkup());
    }
}

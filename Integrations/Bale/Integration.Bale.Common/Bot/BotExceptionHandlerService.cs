namespace VatanAI.Integration.Bale.Common.App;

using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Logging;
using VatanAI.Shared.Common.Telegram;

[AutoRegister]
public class BotExceptionHandlerService
{
    public async Task HandleExceptionAsync(ExceptionContext context, ILogger logger, TelegramBotClient botClient)
    {
        var exp = context.Exception;
        var update = (Update)context.HttpContext.Items["update"]!;

        // bale Retries or discards update based on status code we return
        //context.Result = context.Exception.IsRetriable() ? new StatusCodeResult(500) : new OkResult();
        context.Result = new OkResult();
        context.ExceptionHandled = true;

        string message;
        if (exp is BusinessException)
        {
            message = exp.Message;
        }
        else
        {
            logger.LogError(exp, "Bale webhook failed");
            message = "هنگام پردازش اطلاعات خطا رخ داد.";
        }

        if (update.CallbackQuery != null)
        {
            await botClient.AnswerCallbackQuery(update.CallbackQuery.Id, message);
            return;
        }

        var chatId = update.GetChatId();
        if (chatId.HasValue)
        {
            await botClient.SendMessage(chatId.Value, message);
        }
    }


}

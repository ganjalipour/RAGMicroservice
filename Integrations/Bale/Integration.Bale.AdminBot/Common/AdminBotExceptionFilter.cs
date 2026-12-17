namespace VatanAI.Integration.Bale.AdminBot.Common;

using Microsoft.AspNetCore.Mvc.Filters;


public class AdminBotExceptionFilter(ILogger<AdminBotExceptionFilter> logger, TelegramBotClient adminBot, BotExceptionHandlerService exceptionHandlerService) : IAsyncExceptionFilter
{
    public async Task OnExceptionAsync(ExceptionContext context)
    {
        await exceptionHandlerService.HandleExceptionAsync(context, logger, adminBot);
    }
}
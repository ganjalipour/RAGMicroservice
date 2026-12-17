namespace VatanAI.Integration.Bale.PlatformBot.Common;

using Microsoft.AspNetCore.Mvc.Filters;

public class PlatformBotExceptionFilter(ILogger<PlatformBotExceptionFilter> logger, TelegramBotClient platformBot, BotExceptionHandlerService exceptionHandlerService) : IAsyncExceptionFilter
{
    public async Task OnExceptionAsync(ExceptionContext context)
    {
        await exceptionHandlerService.HandleExceptionAsync(context, logger, platformBot);
    }
}
namespace VatanAI.Integration.Bale.BusinessBot.Common;

using Dot0.Common.ExceptionHandling;
using Microsoft.AspNetCore.Mvc.Filters;


public class BusinessBotExceptionFilter(ILogger<BusinessBotExceptionFilter> logger, BotExceptionHandlerService exceptionHandlerService) : IAsyncExceptionFilter
{
    public async Task OnExceptionAsync(ExceptionContext context)
    {
        var businessBot = (TelegramBotClient)context.HttpContext.Items["businessBot"]!;
        await exceptionHandlerService.HandleExceptionAsync(context, logger, businessBot);
    }
}
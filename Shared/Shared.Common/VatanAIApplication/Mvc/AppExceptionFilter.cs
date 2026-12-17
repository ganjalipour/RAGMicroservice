using Dot0.Common.ExceptionHandling;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using VatanAI.Core.Common.Logging;
namespace VatanAI.Shared.Common.VatanAIApplication.Mvc;

public class AppExceptionFilter(IHostEnvironment hostEnvironment, ILogger<AppLog> logger) : ExceptionFilterAttribute
{
    private readonly IHostEnvironment hostEnvironment = hostEnvironment;
    private readonly ILogger<AppLog> logger = logger;
    private bool isProduction => hostEnvironment.IsProduction();

    public override void OnException(ExceptionContext context)
    {
        var exp = context.Exception;
        ObjectResult result;

        if (exp is BusinessException)
        {
            result = new ObjectResult(new
            {
                message = exp.Message,
            });
        }
        else
        {
            // Unhandled system exception 
            logger.LogException(exp);
            result = new ObjectResult(new
            {
                message = isProduction ? "Something went wrong." : exp.Message,
                innerError = isProduction ? null : exp.InnerException?.Message,
            });
        }

        result.StatusCode = StatusCodes.Status500InternalServerError;
        context.Result = result;
        context.ExceptionHandled = true;
    }

}
using Dot0.Common.ExceptionHandling;
using Microsoft.Extensions.Logging;
namespace VatanAI.Core.Common.Logging;

public static class IloggerExtensions
{
    public static void LogException(this ILogger logger, Exception exception, string? message = null, params object?[] args)
    {
        if (exception is not BusinessException)
        {
            logger.LogError(exception, exception.Message, args);
        }
        else if (exception.InnerException != null && exception.InnerException is not BusinessException)
        {
            logger.LogError(exception.InnerException, exception.InnerException.Message, args);
        }
    }
}

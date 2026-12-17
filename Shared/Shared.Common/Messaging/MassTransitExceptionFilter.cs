using MassTransit;
using Microsoft.Extensions.Logging;
namespace VatanAI.Shared.Common.Messaging;

public class MassTransitExceptionFilter<T> : IFilter<ConsumeContext<T>>
    where T : class
{
    private readonly ILogger<MassTransitExceptionFilter<T>> _logger;

    public MassTransitExceptionFilter(ILogger<MassTransitExceptionFilter<T>> logger)
    {
        _logger = logger;
    }

    public async Task Send(ConsumeContext<T> context, IPipe<ConsumeContext<T>> next)
    {
        try
        {
            await next.Send(context);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Worker exception: MessageType: {MessageType}, MessageId: {MessageId}",
                typeof(T).Name,
                context.MessageId);

            throw; // IMPORTANT: rethrow so MassTransit can retry/fault correctly
        }
    }

    public void Probe(ProbeContext context)
    {
        context.CreateFilterScope("globalExceptionFilter");
    }
}
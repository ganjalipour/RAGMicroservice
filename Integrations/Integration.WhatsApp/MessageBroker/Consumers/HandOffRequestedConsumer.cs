using MassTransit;
using VatanAI.Integration.WhatsApp.Services;
using VatanAI.Shared.Events.Integrations.AI;

namespace VatanAI.Integration.WhatsApp.MessageBroker.Consumers;

/// <summary>
/// Consumes HandOffRequestedEvent and updates conversation status for manual handling
/// </summary>
public class HandOffRequestedConsumer : IConsumer<HandOffRequestedEvent>
{
    private readonly IInboxService _inboxService;
    private readonly IWhatsAppApiClient _apiClient;
    private readonly IWhatsAppConfigService _configService;
    private readonly ILogger<HandOffRequestedConsumer> _logger;

    public HandOffRequestedConsumer(
        IInboxService inboxService,
        IWhatsAppApiClient apiClient,
        IWhatsAppConfigService configService,
        ILogger<HandOffRequestedConsumer> logger)
    {
        _inboxService = inboxService;
        _apiClient = apiClient;
        _configService = configService;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<HandOffRequestedEvent> context)
    {
        var evt = context.Message;

        // Only handle WhatsApp channel
        if (!evt.Channel.Equals("whatsapp", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        _logger.LogInformation(
            "Processing hand-off request for business {BusinessId}, customer {CustomerId}",
            evt.BusinessId, evt.CustomerIdentifier);

        try
        {
            // Create or update conversation as hand-off
            await _inboxService.CreateOrUpdateConversationAsync(
                evt.BusinessId,
                evt.CustomerIdentifier,
                evt.CustomerName,
                isHandoff: true,
                context.CancellationToken);

            // Get config to send acknowledgment
            var config = await _configService.GetConfigAsync(evt.BusinessId, context.CancellationToken);
            if (config != null)
            {
                // Send hand-off acknowledgment to customer
                await _apiClient.SendTextMessageAsync(
                    config.PhoneNumberId,
                    config.AccessToken,
                    evt.CustomerIdentifier,
                    "I'm connecting you with a human agent. Someone from our team will respond shortly. " +
                    "Thank you for your patience!",
                    ct: context.CancellationToken);
            }

            // TODO: Send notification to business owner via preferred channel
            // This could be a push notification, email, or Telegram message

            _logger.LogInformation(
                "Hand-off processed for customer {CustomerId} in business {BusinessId}",
                evt.CustomerIdentifier, evt.BusinessId);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing hand-off for business {BusinessId}", evt.BusinessId);
            throw; // Let MassTransit handle retry
        }
    }
}

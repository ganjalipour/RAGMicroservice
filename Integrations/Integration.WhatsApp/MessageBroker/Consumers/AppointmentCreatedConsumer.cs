using MassTransit;
using VatanAI.Integration.WhatsApp.Services;
using VatanAI.Shared.Events.Integrations.Booking;

namespace VatanAI.Integration.WhatsApp.MessageBroker.Consumers;

/// <summary>
/// Consumes AppointmentCreatedEvent and sends WhatsApp booking confirmation
/// </summary>
public class AppointmentCreatedConsumer : IConsumer<AppointmentCreatedEvent>
{
    private readonly IWhatsAppApiClient _apiClient;
    private readonly IWhatsAppConfigService _configService;
    private readonly ILogger<AppointmentCreatedConsumer> _logger;

    public AppointmentCreatedConsumer(
        IWhatsAppApiClient apiClient,
        IWhatsAppConfigService configService,
        ILogger<AppointmentCreatedConsumer> logger)
    {
        _apiClient = apiClient;
        _configService = configService;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<AppointmentCreatedEvent> context)
    {
        var evt = context.Message;

        // Only send WhatsApp confirmation if customer has WhatsApp ID
        var whatsAppId = evt.CustomerPhone; // WhatsApp uses phone number
        if (string.IsNullOrEmpty(whatsAppId))
        {
            return;
        }

        // Get WhatsApp config for the business
        var config = await _configService.GetConfigAsync(evt.BusinessId, context.CancellationToken);
        if (config == null)
        {
            _logger.LogDebug("No WhatsApp config for business {BusinessId}", evt.BusinessId);
            return;
        }

        try
        {
            // Build confirmation message with interactive buttons
            var appointmentTime = evt.ScheduledAt;
            var confirmationText = $"Your appointment has been confirmed!\n\n" +
                                   $"*{evt.ServiceName}*\n" +
                                   $"Date: {appointmentTime:dddd, MMMM d, yyyy}\n" +
                                   $"Time: {appointmentTime:h:mm tt}\n\n" +
                                   $"We look forward to seeing you!";

            var buttons = new List<(string id, string title)>
            {
                ($"apt:reschedule:{evt.AppointmentId}", "Reschedule"),
                ($"apt:cancel:{evt.AppointmentId}", "Cancel"),
                ("menu:main", "Main Menu")
            };

            var response = await _apiClient.SendInteractiveButtonsAsync(
                config.PhoneNumberId,
                config.AccessToken,
                whatsAppId,
                confirmationText,
                buttons,
                headerText: "Booking Confirmed",
                ct: context.CancellationToken);

            if (response != null)
            {
                _logger.LogInformation(
                    "Sent booking confirmation to {WhatsAppId} for appointment {AppointmentId}",
                    whatsAppId, evt.AppointmentId);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending booking confirmation for appointment {AppointmentId}", evt.AppointmentId);
            // Don't throw - confirmation is non-critical
        }
    }
}

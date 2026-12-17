using MassTransit;
using VatanAI.Integration.WhatsApp.Services;
using VatanAI.Shared.Common.VatanAIApplication.Enums.Integrations;
using VatanAI.Shared.Events.Integrations.Booking;

namespace VatanAI.Integration.WhatsApp.MessageBroker.Consumers;

/// <summary>
/// Consumes AppointmentReminderEvent and sends WhatsApp notifications
/// </summary>
public class AppointmentReminderConsumer : IConsumer<AppointmentReminderEvent>
{
    private readonly IWhatsAppApiClient _apiClient;
    private readonly IWhatsAppConfigService _configService;
    private readonly ILogger<AppointmentReminderConsumer> _logger;

    public AppointmentReminderConsumer(
        IWhatsAppApiClient apiClient,
        IWhatsAppConfigService configService,
        ILogger<AppointmentReminderConsumer> logger)
    {
        _apiClient = apiClient;
        _configService = configService;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<AppointmentReminderEvent> context)
    {
        var evt = context.Message;

        // Only process if WhatsApp is the preferred channel or was booked via WhatsApp
        if (evt.PreferredChannel != BookingChannel.WhatsApp && evt.BookedVia != BookingChannel.WhatsApp)
        {
            _logger.LogDebug("Skipping WhatsApp reminder for appointment {AppointmentId} - different channel", evt.AppointmentId);
            return;
        }

        // Get WhatsApp ID from customer contact
        var whatsAppId = evt.CustomerContact?.WhatsAppId;
        if (string.IsNullOrEmpty(whatsAppId))
        {
            _logger.LogWarning("No WhatsApp ID for customer in appointment {AppointmentId}", evt.AppointmentId);
            return;
        }

        // Get WhatsApp config for the business
        var config = await _configService.GetConfigAsync(evt.BusinessId, context.CancellationToken);
        if (config == null)
        {
            _logger.LogWarning("No WhatsApp config for business {BusinessId}", evt.BusinessId);
            return;
        }

        try
        {
            // Format appointment time in business timezone
            var appointmentTime = evt.ScheduledAt;
            if (!string.IsNullOrEmpty(evt.BusinessTimezone))
            {
                try
                {
                    var tz = TimeZoneInfo.FindSystemTimeZoneById(evt.BusinessTimezone);
                    appointmentTime = TimeZoneInfo.ConvertTimeFromUtc(evt.ScheduledAt, tz);
                }
                catch (TimeZoneNotFoundException)
                {
                    _logger.LogWarning("Unknown timezone: {Timezone}", evt.BusinessTimezone);
                }
            }

            // Determine the template and message based on reminder type
            var templateName = GetTemplateName(evt.ReminderType);
            var bodyParams = new List<string>
            {
                evt.CustomerContact?.Name ?? evt.CustomerName ?? "Valued Customer",
                evt.ServiceName ?? "your appointment",
                appointmentTime.ToString("dddd, MMMM d"),
                appointmentTime.ToString("h:mm tt"),
                evt.BusinessName ?? "our business"
            };

            // Send template message (required for proactive messages outside 24h window)
            var response = await _apiClient.SendTemplateMessageAsync(
                config.PhoneNumberId,
                config.AccessToken,
                whatsAppId,
                templateName,
                evt.CustomerContact?.PreferredLanguage ?? "en",
                bodyParams,
                context.CancellationToken);

            if (response != null)
            {
                _logger.LogInformation(
                    "Sent {ReminderType} reminder to {WhatsAppId} for appointment {AppointmentId}",
                    evt.ReminderType, whatsAppId, evt.AppointmentId);
            }
            else
            {
                _logger.LogWarning(
                    "Failed to send reminder to {WhatsAppId} for appointment {AppointmentId}",
                    whatsAppId, evt.AppointmentId);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error sending WhatsApp reminder for appointment {AppointmentId}", evt.AppointmentId);
            throw; // Let MassTransit handle retry
        }
    }

    private static string GetTemplateName(ReminderType reminderType)
    {
        return reminderType switch
        {
            ReminderType.Confirmation => "appointment_confirmation",
            ReminderType.Hours24 => "appointment_reminder_24h",
            ReminderType.Hours2 => "appointment_reminder_2h",
            _ => "appointment_reminder"
        };
    }
}

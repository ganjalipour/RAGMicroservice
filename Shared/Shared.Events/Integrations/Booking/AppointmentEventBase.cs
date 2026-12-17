using VatanAI.Shared.Common.VatanAIApplication.Enums.Integrations;

namespace VatanAI.Shared.Events.Integrations.Booking;

/// <summary>
/// Base class for all appointment-related events.
/// Contains common properties to reduce duplication (DRY).
/// </summary>
public abstract class AppointmentEventBase
{
    /// <summary>
    /// Appointment ID
    /// </summary>
    public int AppointmentId { get; set; }

    /// <summary>
    /// Business ID (multi-tenant context)
    /// </summary>
    public int BusinessId { get; set; }

    /// <summary>
    /// Customer ID (references CRM.Customer)
    /// </summary>
    public int CustomerId { get; set; }

    /// <summary>
    /// Service ID (references Commerce.Service)
    /// </summary>
    public int ServiceId { get; set; }

    /// <summary>
    /// Scheduled start time (UTC)
    /// </summary>
    public DateTime ScheduledAt { get; set; }

    /// <summary>
    /// When this event occurred (UTC)
    /// </summary>
    public DateTime OccurredAt { get; set; } = DateTime.UtcNow;

    // Denormalized customer info for convenience in consumers
    public string? CustomerName { get; set; }
    public string? CustomerPhone { get; set; }
    public string? CustomerEmail { get; set; }

    // Denormalized service info
    public string? ServiceName { get; set; }
}

/// <summary>
/// Contact information for a customer, used in reminder events
/// </summary>
public record CustomerContactInfo
{
    public string? Name { get; init; }
    public string? Phone { get; init; }
    public string? Email { get; init; }
    public string? TelegramId { get; init; }
    public string? WhatsAppId { get; init; }
    public string? PreferredLanguage { get; init; }
    public string? Timezone { get; init; }

    /// <summary>
    /// Gets the recipient ID for the specified channel
    /// </summary>
    public string? GetRecipientId(BookingChannel channel) =>
        channel switch
        {
            BookingChannel.Telegram => TelegramId,
            BookingChannel.WhatsApp => WhatsAppId,
            BookingChannel.Sms => Phone,
            BookingChannel.Email => Email,
            BookingChannel.Call => Phone,
            _ => null
        };

    /// <summary>
    /// Gets the first available channel with contact info
    /// </summary>
    public (BookingChannel Channel, string RecipientId)? GetFirstAvailableChannel()
    {
        if (!string.IsNullOrEmpty(TelegramId))
            return (BookingChannel.Telegram, TelegramId);
        if (!string.IsNullOrEmpty(WhatsAppId))
            return (BookingChannel.WhatsApp, WhatsAppId);
        if (!string.IsNullOrEmpty(Phone))
            return (BookingChannel.Sms, Phone);
        if (!string.IsNullOrEmpty(Email))
            return (BookingChannel.Email, Email);
        return null;
    }
}

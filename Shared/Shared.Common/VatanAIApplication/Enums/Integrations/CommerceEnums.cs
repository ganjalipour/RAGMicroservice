// Commerce integration enums
namespace VatanAI.Shared.Common.VatanAIApplication.Enums.Integrations;

/// <summary>
/// Price type for services
/// </summary>
public enum ServicePriceType : byte
{
    Fixed = 1,
    From = 2,
    Free = 3
}

/// <summary>
/// Channel through which a booking was made or notification should be sent
/// </summary>
public enum BookingChannel : byte
{
    Unknown = 0,
    Call = 1,
    Telegram = 2,
    WhatsApp = 3,
    Web = 4,
    Sms = 5,
    Email = 6
}

/// <summary>
/// Type of appointment reminder
/// </summary>
public enum ReminderType : byte
{
    /// <summary>
    /// Booking confirmation sent immediately after booking
    /// </summary>
    Confirmation = 1,

    /// <summary>
    /// Reminder sent 24 hours before appointment
    /// </summary>
    Hours24 = 2,

    /// <summary>
    /// Reminder sent 2 hours before appointment
    /// </summary>
    Hours2 = 3
}

/// <summary>
/// Extension methods for booking enums
/// </summary>
public static class BookingEnumExtensions
{
    /// <summary>
    /// Gets the cross-channel for reminders (different from booking channel)
    /// </summary>
    public static BookingChannel GetCrossChannel(this BookingChannel bookingChannel) =>
        bookingChannel switch
        {
            BookingChannel.Call => BookingChannel.Telegram,
            BookingChannel.Telegram => BookingChannel.WhatsApp,
            BookingChannel.WhatsApp => BookingChannel.Telegram,
            BookingChannel.Web => BookingChannel.Telegram,
            BookingChannel.Sms => BookingChannel.Telegram,
            BookingChannel.Email => BookingChannel.Telegram,
            _ => BookingChannel.Telegram
        };

    /// <summary>
    /// Parses a string to BookingChannel enum
    /// </summary>
    public static BookingChannel ParseChannel(string? channel) =>
        channel?.ToLowerInvariant() switch
        {
            "call" or "voip" => BookingChannel.Call,
            "telegram" => BookingChannel.Telegram,
            "whatsapp" => BookingChannel.WhatsApp,
            "web" => BookingChannel.Web,
            "sms" => BookingChannel.Sms,
            "email" => BookingChannel.Email,
            _ => BookingChannel.Unknown
        };

    /// <summary>
    /// Converts BookingChannel to lowercase string for compatibility
    /// </summary>
    public static string ToLowerString(this BookingChannel channel) =>
        channel switch
        {
            BookingChannel.Call => "call",
            BookingChannel.Telegram => "telegram",
            BookingChannel.WhatsApp => "whatsapp",
            BookingChannel.Web => "web",
            BookingChannel.Sms => "sms",
            BookingChannel.Email => "email",
            _ => "unknown"
        };

    /// <summary>
    /// Gets the hours until appointment for a reminder type
    /// </summary>
    public static int GetHoursUntil(this ReminderType type) =>
        type switch
        {
            ReminderType.Confirmation => 0,
            ReminderType.Hours24 => 24,
            ReminderType.Hours2 => 2,
            _ => 24
        };
}

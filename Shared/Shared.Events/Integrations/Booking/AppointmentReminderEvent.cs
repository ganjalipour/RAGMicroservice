using VatanAI.Shared.Common.VatanAIApplication.Enums.Integrations;

namespace VatanAI.Shared.Events.Integrations.Booking;

/// <summary>
/// Event raised to trigger appointment reminder notifications
/// </summary>
public class AppointmentReminderEvent : AppointmentEventBase
{
    /// <summary>
    /// Type of reminder (Confirmation, 24h, 2h)
    /// </summary>
    public ReminderType ReminderType { get; set; } = ReminderType.Hours24;

    /// <summary>
    /// Channel the appointment was booked through
    /// </summary>
    public BookingChannel BookedVia { get; set; }

    /// <summary>
    /// Preferred channel for sending the reminder (cross-channel strategy)
    /// </summary>
    public BookingChannel PreferredChannel { get; set; }

    /// <summary>
    /// Customer contact information for multi-channel delivery
    /// </summary>
    public CustomerContactInfo? CustomerContact { get; set; }

    /// <summary>
    /// Business name for display
    /// </summary>
    public string? BusinessName { get; set; }

    /// <summary>
    /// Business timezone for local time display (IANA format)
    /// </summary>
    public string? BusinessTimezone { get; set; }

    /// <summary>
    /// Hours until the appointment (for display purposes)
    /// </summary>
    public int HoursUntilAppointment => ReminderType.GetHoursUntil();
}

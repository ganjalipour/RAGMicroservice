using VatanAI.Shared.Common.VatanAIApplication.Enums.Integrations;

namespace VatanAI.Shared.Events.Integrations.Booking;

/// <summary>
/// Event raised when a new appointment is created
/// </summary>
public class AppointmentCreatedEvent : AppointmentEventBase
{
    public DateTime EndAt { get; set; }
    public BookingChannel Channel { get; set; }
    public bool RequiresConfirmation { get; set; }
    public int ServiceDurationMinutes { get; set; }
    public int? AssignedUserId { get; set; }
}

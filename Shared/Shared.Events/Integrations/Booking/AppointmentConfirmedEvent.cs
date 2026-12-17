namespace VatanAI.Shared.Events.Integrations.Booking;

/// <summary>
/// Event raised when an appointment is confirmed by the business
/// </summary>
public class AppointmentConfirmedEvent : AppointmentEventBase
{
    public DateTime EndAt { get; set; }
}

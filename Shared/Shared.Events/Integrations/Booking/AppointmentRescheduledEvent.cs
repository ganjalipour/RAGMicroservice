namespace VatanAI.Shared.Events.Integrations.Booking;

/// <summary>
/// Event raised when an appointment is rescheduled
/// </summary>
public class AppointmentRescheduledEvent : AppointmentEventBase
{
    public DateTime PreviousScheduledAt { get; set; }
    public DateTime NewEndAt { get; set; }
    public bool RescheduledByCustomer { get; set; }
}

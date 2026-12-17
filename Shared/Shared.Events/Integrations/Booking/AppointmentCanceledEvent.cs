namespace VatanAI.Shared.Events.Integrations.Booking;

/// <summary>
/// Event raised when an appointment is canceled
/// </summary>
public class AppointmentCanceledEvent : AppointmentEventBase
{
    public string? CancellationReason { get; set; }
    public bool CanceledByCustomer { get; set; }
}

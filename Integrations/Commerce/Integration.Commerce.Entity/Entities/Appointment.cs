using VatanAI.Shared.Common.VatanAIApplication.Enums.Integrations;

namespace VatanAI.Integrations.Commerce.Entity.Entities;

/// <summary>
/// Appointment status enum
/// </summary>
public enum AppointmentStatus
{
    /// <summary>
    /// Awaiting business confirmation (when RequireConfirmation is true)
    /// </summary>
    PendingConfirmation = 0,

    /// <summary>
    /// Confirmed by business or auto-confirmed
    /// </summary>
    Confirmed = 1,

    /// <summary>
    /// Appointment completed successfully
    /// </summary>
    Completed = 2,

    /// <summary>
    /// Canceled by customer or business
    /// </summary>
    Canceled = 3,

    /// <summary>
    /// Customer didn't show up
    /// </summary>
    NoShow = 4
}

/// <summary>
/// Appointment entity - represents a booking made by a customer for a service.
/// </summary>
public class Appointment : AppEntity
{
    /// <summary>
    /// Business ID (references Core.Business)
    /// </summary>
    public int BusinessId { get; set; }

    /// <summary>
    /// Customer ID (references CRM.Customer - fetched via gRPC when needed)
    /// </summary>
    public int CustomerId { get; set; }

    /// <summary>
    /// Service ID (references Commerce.Service)
    /// </summary>
    public int ServiceId { get; set; }

    /// <summary>
    /// Assigned staff member ID (references Core.User), optional
    /// </summary>
    public int? AssignedUserId { get; set; }

    /// <summary>
    /// Assigned staff member name (denormalized for display)
    /// </summary>
    public string? AssignedUsername { get; set; }

    /// <summary>
    /// Scheduled start time (UTC)
    /// </summary>
    public DateTime ScheduledAt { get; set; }

    /// <summary>
    /// Scheduled end time (UTC), calculated from service duration
    /// </summary>
    public DateTime EndAt { get; set; }

    /// <summary>
    /// Current status of the appointment
    /// </summary>
    public AppointmentStatus Status { get; set; }

    /// <summary>
    /// Note from the customer when booking
    /// </summary>
    public string? CustomerNote { get; set; }

    /// <summary>
    /// Note from the business
    /// </summary>
    public string? BusinessNote { get; set; }

    /// <summary>
    /// Reason for cancellation (if canceled)
    /// </summary>
    public string? CancellationReason { get; set; }

    /// <summary>
    /// Channel through which the appointment was created
    /// </summary>
    public BookingChannel Channel { get; set; }

    /// <summary>
    /// When the appointment was created
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// When the appointment was confirmed (if applicable)
    /// </summary>
    public DateTime? ConfirmedAt { get; set; }

    /// <summary>
    /// When the appointment was canceled (if applicable)
    /// </summary>
    public DateTime? CanceledAt { get; set; }

    /// <summary>
    /// When the booking confirmation was sent (if applicable)
    /// </summary>
    public DateTime? ConfirmationSentAt { get; set; }

    /// <summary>
    /// When the 24-hour reminder was sent (if applicable)
    /// </summary>
    public DateTime? Reminder24hSentAt { get; set; }

    /// <summary>
    /// When the 2-hour reminder was sent (if applicable)
    /// </summary>
    public DateTime? Reminder2hSentAt { get; set; }

    /// <summary>
    /// AI-generated summary of the booking conversation (~15 words)
    /// </summary>
    public string? AiSummary { get; set; }

    // Navigation properties
    public Service Service { get; set; } = null!;

    public Appointment()
    {
        CreatedAt = DateTime.UtcNow;
    }

    public Appointment(
        int businessId,
        int customerId,
        int serviceId,
        DateTime scheduledAt,
        DateTime endAt,
        BookingChannel channel,
        bool requireConfirmation = false) : this()
    {
        BusinessId = businessId;
        CustomerId = customerId;
        ServiceId = serviceId;
        ScheduledAt = scheduledAt;
        EndAt = endAt;
        Channel = channel;
        Status = requireConfirmation ? AppointmentStatus.PendingConfirmation : AppointmentStatus.Confirmed;

        if (!requireConfirmation)
        {
            ConfirmedAt = DateTime.UtcNow;
        }
    }
}

namespace VatanAI.Integrations.Commerce.Entity.Entities;

/// <summary>
/// TimeSlot - Defines availability windows for booking appointments.
/// Can be general (for all services) or specific to a service.
/// Can also be specific to a staff member (UserId).
/// Must be validated against BusinessWorkingHours from Core service.
/// </summary>
public class TimeSlot : AppEntity
{
    /// <summary>
    /// Business ID (references Core.Business)
    /// </summary>
    public int BusinessId { get; set; }

    /// <summary>
    /// If set, this time slot only applies to this specific service.
    /// If null, applies to all services (business-wide default).
    /// </summary>
    public int? ServiceId { get; set; }

    /// <summary>
    /// If set, this time slot only applies to this specific staff member.
    /// If null, applies to any available staff (or business-wide if no staff assigned).
    /// </summary>
    public int? UserId { get; set; }

    /// <summary>
    /// Day of week this slot is available (0 = Sunday, 6 = Saturday)
    /// </summary>
    public DayOfWeek DayOfWeek { get; set; }

    /// <summary>
    /// Start time of the availability window
    /// </summary>
    public TimeOnly StartTime { get; set; }

    /// <summary>
    /// End time of the availability window
    /// </summary>
    public TimeOnly EndTime { get; set; }

    /// <summary>
    /// Duration of each bookable slot in minutes (e.g., 15, 30, 60)
    /// </summary>
    public int SlotDurationMinutes { get; set; }

    /// <summary>
    /// Maximum number of concurrent bookings allowed in this slot
    /// </summary>
    public int MaxConcurrentBookings { get; set; } = 1;

    /// <summary>
    /// Whether this time slot is currently active
    /// </summary>
    public bool IsActive { get; set; } = true;

    // Navigation properties
    public Service? Service { get; set; }

    public TimeSlot()
    {
    }

    public TimeSlot(int businessId, DayOfWeek dayOfWeek, TimeOnly startTime, TimeOnly endTime, int slotDurationMinutes)
    {
        BusinessId = businessId;
        DayOfWeek = dayOfWeek;
        StartTime = startTime;
        EndTime = endTime;
        SlotDurationMinutes = slotDurationMinutes;
    }
}

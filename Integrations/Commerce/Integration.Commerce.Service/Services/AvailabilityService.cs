//using Microsoft.Extensions.Logging;
//using VatanAI.Shared.Common.Integrations;

//namespace VatanAI.Integrations.Commerce.Service.Services;

///// <summary>
///// Service for checking appointment availability
///// </summary>
//public class AvailabilityService(
//    AppointmentService appointmentService,
//    TimeSlotService timeSlotService,
//    ILogger<AvailabilityService> logger)
//{
//    /// <summary>
//    /// Get available slots for booking on a specific date
//    /// </summary>
//    public async Task<List<AvailableSlot>> GetAvailableSlotsAsync(
//        int businessId, int serviceId, DateOnly date, string timezone,
//        BookingIntegrationConfig config, int? preferredUserId = null,
//        int? excludeAppointmentId = null, CancellationToken ct = default)
//    {
//        var tz = GetTimezone(timezone);

//        // Get configured time slots with fallback logic
//        var timeSlots = await timeSlotService.GetTimeSlotsWithFallbackAsync(
//            businessId, serviceId, preferredUserId, date.DayOfWeek, ct);

//        var calculatedSlots = timeSlotService.GetAvailableSlotsForDate(timeSlots, date, tz);
//        if (calculatedSlots.Count == 0) return [];

//        // Get existing bookings (for the staff member if specified)
//        var existingBookings = await appointmentService.GetBookedAppointmentsForRangeAsync(
//            businessId, serviceId,
//            calculatedSlots.First().Start,
//            calculatedSlots.Last().End,
//            preferredUserId, ct);

//        if (excludeAppointmentId.HasValue)
//            existingBookings = existingBookings.Where(b => b.Id != excludeAppointmentId.Value).ToList();

//        // Filter available slots
//        var now = DateTime.UtcNow;
//        var minTime = now.AddHours(config.MinAdvanceBookingHours);
//        var maxTime = now.AddDays(config.MaxAdvanceBookingDays);

//        return calculatedSlots
//            .Where(slot => slot.Start >= minTime && slot.Start <= maxTime)
//            .Select(slot =>
//            {
//                var overlapping = existingBookings.Count(b => b.ScheduledAt < slot.End && b.EndAt > slot.Start);
//                var remaining = slot.MaxConcurrent - overlapping;

//                if (remaining <= 0) return null;

//                var localStart = TimeZoneInfo.ConvertTimeFromUtc(slot.Start, tz);
//                var localEnd = TimeZoneInfo.ConvertTimeFromUtc(slot.End, tz);

//                return new AvailableSlot
//                {
//                    StartTimeUtc = slot.Start,
//                    EndTimeUtc = slot.End,
//                    LocalStartTime = localStart.ToString("HH:mm"),
//                    LocalEndTime = localEnd.ToString("HH:mm"),
//                    RemainingCapacity = remaining,
//                    UserId = slot.UserId
//                };
//            })
//            .Where(s => s != null)
//            .Cast<AvailableSlot>()
//            .ToList();
//    }

//    /// <summary>
//    /// Check if a specific time slot is available
//    /// </summary>
//    public async Task<bool> IsSlotAvailableAsync(
//        int businessId, int serviceId, DateTime scheduledAt, int durationMinutes,
//        int? preferredUserId = null, int? excludeAppointmentId = null,
//        CancellationToken ct = default)
//    {
//        var endAt = scheduledAt.AddMinutes(durationMinutes);

//        // Check time slots exist for this day/time
//        var timeSlots = await timeSlotService.GetTimeSlotsWithFallbackAsync(
//            businessId, serviceId, preferredUserId, scheduledAt.DayOfWeek, ct);

//        if (timeSlots.Count == 0) return false;

//        var requestedTime = TimeOnly.FromDateTime(scheduledAt);
//        var requestedEndTime = TimeOnly.FromDateTime(endAt);

//        var matchingSlot = timeSlots.FirstOrDefault(ts =>
//            ts.DayOfWeek == scheduledAt.DayOfWeek &&
//            requestedTime >= ts.StartTime &&
//            requestedEndTime <= ts.EndTime);

//        if (matchingSlot == null)
//        {
//            logger.LogDebug("Time {Time} not within configured slots for business {BusinessId}", scheduledAt, businessId);
//            return false;
//        }

//        // Check for overlapping bookings
//        var existingBookings = await appointmentService.GetBookedAppointmentsForRangeAsync(
//            businessId, serviceId, scheduledAt, endAt, preferredUserId, ct);

//        if (excludeAppointmentId.HasValue)
//            existingBookings = existingBookings.Where(b => b.Id != excludeAppointmentId.Value).ToList();

//        return !existingBookings.Any(b => b.ScheduledAt < endAt && b.EndAt > scheduledAt);
//    }

//    /// <summary>
//    /// Validate booking against business rules
//    /// </summary>
//    public ValidationResult ValidateBooking(DateTime scheduledAt, BookingIntegrationConfig config)
//    {
//        var now = DateTime.UtcNow;

//        if (scheduledAt < now)
//            return ValidationResult.Fail("Cannot book appointments in the past.");

//        if (scheduledAt < now.AddHours(config.MinAdvanceBookingHours))
//            return ValidationResult.Fail($"Appointments must be booked at least {config.MinAdvanceBookingHours} hour(s) in advance.");

//        if (scheduledAt > now.AddDays(config.MaxAdvanceBookingDays))
//            return ValidationResult.Fail($"Appointments cannot be booked more than {config.MaxAdvanceBookingDays} days in advance.");

//        return ValidationResult.Ok();
//    }

//    /// <summary>
//    /// Validate cancellation against business rules
//    /// </summary>
//    public ValidationResult ValidateCancellation(Appointment appointment, BookingIntegrationConfig config, bool byCustomer)
//    {
//        if (!byCustomer) return ValidationResult.Ok();

//        if (!config.AllowClientCancellation)
//            return ValidationResult.Fail("Customer cancellation is not allowed.");

//        // CancellationWindowHours = 0 means no time restriction (can cancel anytime)
//        if (config.CancellationWindowHours > 0)
//        {
//            var hoursUntil = (appointment.ScheduledAt - DateTime.UtcNow).TotalHours;
//            if (hoursUntil < config.CancellationWindowHours)
//                return ValidationResult.Fail($"Appointments must be canceled at least {config.CancellationWindowHours} hours in advance.");
//        }

//        return ValidationResult.Ok();
//    }

//    /// <summary>
//    /// Validate reschedule against business rules
//    /// </summary>
//    public ValidationResult ValidateReschedule(
//        Appointment appointment, DateTime newScheduledAt, BookingIntegrationConfig config, bool byCustomer)
//    {
//        if (!byCustomer) return ValidateBooking(newScheduledAt, config);

//        if (!config.AllowClientReschedule)
//            return ValidationResult.Fail("Customer rescheduling is not allowed.");

//        return ValidateBooking(newScheduledAt, config);
//    }

//    private TimeZoneInfo GetTimezone(string? timezone)
//    {
//        if (string.IsNullOrEmpty(timezone)) return TimeZoneInfo.Utc;

//        try { return TimeZoneInfo.FindSystemTimeZoneById(timezone); }
//        catch (TimeZoneNotFoundException)
//        {
//            logger.LogWarning("Invalid timezone {Timezone}, using UTC", timezone);
//            return TimeZoneInfo.Utc;
//        }
//    }
//}

///// <summary>
///// Available booking slot
///// </summary>
//public record AvailableSlot
//{
//    public DateTime StartTimeUtc { get; init; }
//    public DateTime EndTimeUtc { get; init; }
//    public string LocalStartTime { get; init; } = "";
//    public string LocalEndTime { get; init; } = "";
//    public int RemainingCapacity { get; init; }
//    public int? UserId { get; init; }
//}

///// <summary>
///// Validation result
///// </summary>
//public record ValidationResult(bool IsValid, string? ErrorMessage = null)
//{
//    public static ValidationResult Ok() => new(true);
//    public static ValidationResult Fail(string message) => new(false, message);
//}

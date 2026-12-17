//using Microsoft.Extensions.Logging;
//using VatanAI.Shared.Grpc.Core;

//namespace VatanAI.Integrations.Commerce.Service.Services;

///// <summary>
///// Service for managing time slots (availability windows)
///// </summary>
//public class TimeSlotService(
//    CommerceDbContext db,
//    BusinessHoursService.BusinessHoursServiceClient businessHoursClient,
//    ILogger<TimeSlotService> logger)
//{
//    public async Task<List<TimeSlot>> GetTimeSlotsAsync(
//        int businessId, int? serviceId = null, int? userId = null,
//        bool activeOnly = true, CancellationToken ct = default)
//    {
//        var query = db.TimeSlots.Where(t => t.BusinessId == businessId);

//        // Filter by service (include null = applies to all services)
//        if (serviceId is > 0)
//            query = query.Where(t => t.ServiceId == null || t.ServiceId == serviceId.Value);

//        // Filter by user (include null = applies to any staff)
//        if (userId is > 0)
//            query = query.Where(t => t.UserId == null || t.UserId == userId.Value);

//        if (activeOnly)
//            query = query.Where(t => t.IsActive);

//        return await query.OrderBy(t => t.DayOfWeek).ThenBy(t => t.StartTime).ToListAsync(ct);
//    }

//    /// <summary>
//    /// Get time slots with fallback hierarchy:
//    /// 1. Service + User specific
//    /// 2. Service specific (any user)
//    /// 3. User specific (any service)
//    /// 4. Business-wide defaults (both null)
//    /// </summary>
//    public async Task<List<TimeSlot>> GetTimeSlotsWithFallbackAsync(
//        int businessId, int serviceId, int? preferredUserId = null,
//        DayOfWeek? dayOfWeek = null, CancellationToken ct = default)
//    {
//        var query = db.TimeSlots
//            .Where(t => t.BusinessId == businessId && t.IsActive);

//        if (dayOfWeek.HasValue)
//            query = query.Where(t => t.DayOfWeek == dayOfWeek.Value);

//        // If customer prefers a specific staff member
//        if (preferredUserId.HasValue && preferredUserId > 0)
//        {
//            // Try service + user specific
//            var userServiceSlots = await query
//                .Where(t => t.UserId == preferredUserId && t.ServiceId == serviceId)
//                .ToListAsync(ct);
//            if (userServiceSlots.Count > 0) return userServiceSlots;

//            // Fall back to user's general availability
//            var userSlots = await query
//                .Where(t => t.UserId == preferredUserId && t.ServiceId == null)
//                .ToListAsync(ct);
//            if (userSlots.Count > 0) return userSlots;
//        }

//        // Service-specific slots (any staff)
//        var serviceSlots = await query
//            .Where(t => t.ServiceId == serviceId && t.UserId == null)
//            .ToListAsync(ct);
//        if (serviceSlots.Count > 0) return serviceSlots;

//        // Business-wide defaults (both null)
//        return await query
//            .Where(t => t.ServiceId == null && t.UserId == null)
//            .ToListAsync(ct);
//    }

//    public async Task<TimeSlot?> GetByIdAsync(int id, int businessId, CancellationToken ct = default)
//        => await db.TimeSlots.FirstOrDefaultAsync(t => t.Id == id && t.BusinessId == businessId, ct);

//    public async Task<(TimeSlot? Slot, string? Error)> CreateAsync(
//        int businessId, DayOfWeek dayOfWeek, TimeOnly startTime, TimeOnly endTime,
//        int slotDurationMinutes, int? serviceId = null, int? userId = null,
//        int maxConcurrent = 1, CancellationToken ct = default)
//    {
//        var validation = await ValidateAgainstWorkingHoursAsync(businessId, dayOfWeek, startTime, endTime, ct);
//        if (!validation.IsValid) return (null, validation.Error);

//        var slot = new TimeSlot(businessId, dayOfWeek, startTime, endTime, slotDurationMinutes)
//        {
//            ServiceId = serviceId > 0 ? serviceId : null,
//            UserId = userId > 0 ? userId : null,
//            MaxConcurrentBookings = maxConcurrent
//        };

//        db.TimeSlots.Add(slot);
//        await db.SaveChangesAsync(ct);

//        logger.LogInformation("Created time slot {Id} for business {BusinessId}", slot.Id, businessId);
//        return (slot, null);
//    }

//    /// <summary>
//    /// Create default time slots for a business (Mon-Fri, 9am-5pm, 30-minute slots)
//    /// </summary>
//    public async Task<List<TimeSlot>> CreateDefaultTimeSlotsAsync(
//        int businessId, int slotDurationMinutes = 30, CancellationToken ct = default)
//    {
//        var existingSlots = await db.TimeSlots
//            .Where(t => t.BusinessId == businessId && t.ServiceId == null && t.UserId == null)
//            .AnyAsync(ct);

//        if (existingSlots)
//        {
//            logger.LogInformation("Business {BusinessId} already has default time slots", businessId);
//            return [];
//        }

//        var defaultSlots = new List<TimeSlot>();
//        for (var day = DayOfWeek.Monday; day <= DayOfWeek.Friday; day++)
//        {
//            defaultSlots.Add(new TimeSlot
//            {
//                BusinessId = businessId,
//                ServiceId = null,  // Applies to ALL services
//                UserId = null,     // Applies to ANY staff
//                DayOfWeek = day,
//                StartTime = new TimeOnly(9, 0),
//                EndTime = new TimeOnly(17, 0),
//                SlotDurationMinutes = slotDurationMinutes,
//                MaxConcurrentBookings = 1,
//                IsActive = true
//            });
//        }

//        db.TimeSlots.AddRange(defaultSlots);
//        await db.SaveChangesAsync(ct);

//        logger.LogInformation("Created {Count} default time slots for business {BusinessId}",
//            defaultSlots.Count, businessId);

//        return defaultSlots;
//    }

//    public async Task<(TimeSlot? Slot, string? Error)> UpdateAsync(
//        int id, int businessId,
//        int? serviceId = null, int? userId = null, DayOfWeek? dayOfWeek = null,
//        TimeOnly? startTime = null, TimeOnly? endTime = null,
//        int? slotDurationMinutes = null, int? maxConcurrent = null, bool? isActive = null,
//        CancellationToken ct = default)
//    {
//        var slot = await GetByIdAsync(id, businessId, ct);
//        if (slot == null) return (null, "Time slot not found");

//        // Validate with effective values
//        var validation = await ValidateAgainstWorkingHoursAsync(
//            businessId,
//            dayOfWeek ?? slot.DayOfWeek,
//            startTime ?? slot.StartTime,
//            endTime ?? slot.EndTime, ct);

//        if (!validation.IsValid) return (null, validation.Error);

//        if (serviceId.HasValue) slot.ServiceId = serviceId > 0 ? serviceId : null;
//        if (userId.HasValue) slot.UserId = userId > 0 ? userId : null;
//        if (dayOfWeek.HasValue) slot.DayOfWeek = dayOfWeek.Value;
//        if (startTime.HasValue) slot.StartTime = startTime.Value;
//        if (endTime.HasValue) slot.EndTime = endTime.Value;
//        if (slotDurationMinutes.HasValue) slot.SlotDurationMinutes = slotDurationMinutes.Value;
//        if (maxConcurrent.HasValue) slot.MaxConcurrentBookings = maxConcurrent.Value;
//        if (isActive.HasValue) slot.IsActive = isActive.Value;

//        await db.SaveChangesAsync(ct);
//        return (slot, null);
//    }

//    public async Task<bool> DeleteAsync(int id, int businessId, CancellationToken ct = default)
//    {
//        var slot = await GetByIdAsync(id, businessId, ct);
//        if (slot == null) return false;

//        db.TimeSlots.Remove(slot);
//        await db.SaveChangesAsync(ct);

//        logger.LogInformation("Deleted time slot {Id} for business {BusinessId}", id, businessId);
//        return true;
//    }

//    /// <summary>
//    /// Calculate available booking slots for a specific date
//    /// </summary>
//    public List<(DateTime Start, DateTime End, int MaxConcurrent, int? UserId)> GetAvailableSlotsForDate(
//        List<TimeSlot> timeSlots, DateOnly date, TimeZoneInfo timezone)
//    {
//        var result = new List<(DateTime, DateTime, int, int?)>();

//        foreach (var slot in timeSlots.Where(t => t.DayOfWeek == date.DayOfWeek && t.IsActive))
//        {
//            var current = slot.StartTime;
//            while (current.AddMinutes(slot.SlotDurationMinutes) <= slot.EndTime)
//            {
//                var localStart = new DateTime(date.Year, date.Month, date.Day,
//                    current.Hour, current.Minute, 0, DateTimeKind.Unspecified);

//                result.Add((
//                    TimeZoneInfo.ConvertTimeToUtc(localStart, timezone),
//                    TimeZoneInfo.ConvertTimeToUtc(localStart.AddMinutes(slot.SlotDurationMinutes), timezone),
//                    slot.MaxConcurrentBookings,
//                    slot.UserId));

//                current = current.AddMinutes(slot.SlotDurationMinutes);
//            }
//        }

//        return result.OrderBy(s => s.Item1).ToList();
//    }

//    private async Task<(bool IsValid, string? Error)> ValidateAgainstWorkingHoursAsync(
//        int businessId, DayOfWeek dayOfWeek, TimeOnly startTime, TimeOnly endTime, CancellationToken ct)
//    {
//        if (startTime >= endTime)
//            return (false, "Start time must be before end time");

//        try
//        {
//            var workingHours = await businessHoursClient.GetWorkingHoursAsync(
//                new GetWorkingHoursRequest { BusinessId = businessId }, cancellationToken: ct);

//            if (!workingHours.Found)
//                return (false, "Business not found");

//            var dayHours = GetDayHours(workingHours, dayOfWeek);

//            if (!dayHours.IsOpen)
//                return (false, $"Business is closed on {dayOfWeek}");

//            if (string.IsNullOrEmpty(dayHours.FromTime) || string.IsNullOrEmpty(dayHours.ToTime))
//                return (false, $"Working hours not configured for {dayOfWeek}");

//            if (!TimeOnly.TryParse(dayHours.FromTime, out var openTime) ||
//                !TimeOnly.TryParse(dayHours.ToTime, out var closeTime))
//                return (false, "Invalid working hours configuration");

//            if (startTime < openTime)
//                return (false, $"Start time {startTime:HH:mm} is before business opens at {openTime:HH:mm}");

//            if (endTime > closeTime)
//                return (false, $"End time {endTime:HH:mm} is after business closes at {closeTime:HH:mm}");

//            return (true, null);
//        }
//        catch (Exception ex)
//        {
//            logger.LogError(ex, "Error validating working hours for business {BusinessId}", businessId);
//            return (false, "Failed to validate against business working hours");
//        }
//    }

//    private static DayHours GetDayHours(WorkingHoursDto hours, DayOfWeek day) => day switch
//    {
//        DayOfWeek.Sunday => hours.Sunday,
//        DayOfWeek.Monday => hours.Monday,
//        DayOfWeek.Tuesday => hours.Tuesday,
//        DayOfWeek.Wednesday => hours.Wednesday,
//        DayOfWeek.Thursday => hours.Thursday,
//        DayOfWeek.Friday => hours.Friday,
//        DayOfWeek.Saturday => hours.Saturday,
//        _ => new DayHours { IsOpen = false }
//    };
//}

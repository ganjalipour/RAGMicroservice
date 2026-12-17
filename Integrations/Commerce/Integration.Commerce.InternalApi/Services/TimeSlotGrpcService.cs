//using Grpc.Core;
//using System.Text.Json;
//using VatanAI.Integrations.Commerce.Entity.Entities;
//using VatanAI.Integrations.Commerce.Service.Services;
//using VatanAI.Shared.Common.Integrations;
//using VatanAI.Shared.Grpc.Core;
//using TimeSlotGrpc = VatanAI.Shared.Grpc.Integrations.Booking;

//namespace VatanAI.Integrations.Commerce.InternalApi.Services;

//public class TimeSlotGrpcService(
//    TimeSlotService slots,
//    AvailabilityService availability,
//    IntegrationInstance.IntegrationInstanceClient integrationClient,
//    ILogger<TimeSlotGrpcService> logger) : TimeSlotGrpc.TimeSlotService.TimeSlotServiceBase
//{
//    public override async Task<TimeSlotGrpc.GetTimeSlotsResponse> GetTimeSlots(TimeSlotGrpc.GetTimeSlotsRequest request, ServerCallContext context)
//    {
//        var items = await slots.GetTimeSlotsAsync(
//            request.BusinessId,
//            request.ServiceId > 0 ? request.ServiceId : null,
//            null, // No userId filter for listing
//            request.ActiveOnly,
//            context.CancellationToken);

//        var response = new TimeSlotGrpc.GetTimeSlotsResponse();
//        response.TimeSlots.AddRange(items.Select(ToDto));
//        return response;
//    }

//    public override async Task<TimeSlotGrpc.GetAvailableSlotsResponse> GetAvailableSlots(TimeSlotGrpc.GetAvailableSlotsRequest request, ServerCallContext context)
//    {
//        var date = ParseDate(request.Date);
//        var tz = GetTimezone(request.Timezone);
//        var ct = context.CancellationToken;

//        // Get booking config
//        var config = await GetBookingConfigAsync(request.BusinessId, ct);

//        // Get excluded appointment IDs
//        HashSet<int> excludedIds = [.. request.ExcludedAppointmentIds];

//        // Use AvailabilityService for proper fallback logic with staff preference
//        var preferredUserId = request.PreferredUserId > 0 ? request.PreferredUserId : (int?)null;

//        var availableSlots = await availability.GetAvailableSlotsAsync(
//            request.BusinessId,
//            request.ServiceId,
//            date,
//            request.Timezone,
//            config,
//            preferredUserId,
//            excludedIds.FirstOrDefault(), // Pass first excluded for rescheduling
//            ct);

//        var response = new TimeSlotGrpc.GetAvailableSlotsResponse
//        {
//            Date = date.ToString("O"),
//            Timezone = tz.Id
//        };

//        foreach (var slot in availableSlots)
//        {
//            response.Slots.Add(new TimeSlotGrpc.AvailableSlot
//            {
//                StartTime = slot.StartTimeUtc.ToString("O"),
//                EndTime = slot.EndTimeUtc.ToString("O"),
//                LocalStartTime = slot.LocalStartTime,
//                LocalEndTime = slot.LocalEndTime,
//                RemainingCapacity = slot.RemainingCapacity,
//                UserId = slot.UserId ?? 0,
//                UserName = "" // TODO: Fetch user name from Core service if needed
//            });
//        }

//        return response;
//    }

//    public override async Task<TimeSlotGrpc.TimeSlotDto> CreateTimeSlot(TimeSlotGrpc.CreateTimeSlotRequest request, ServerCallContext context)
//    {
//        var (slot, error) = await slots.CreateAsync(
//            request.BusinessId,
//            (DayOfWeek)request.DayOfWeek,
//            ParseTime(request.StartTime, "start time"),
//            ParseTime(request.EndTime, "end time"),
//            request.SlotDurationMinutes,
//            request.ServiceId > 0 ? request.ServiceId : null,
//            request.UserId > 0 ? request.UserId : null,
//            request.MaxConcurrentBookings > 0 ? request.MaxConcurrentBookings : 1,
//            context.CancellationToken);

//        if (slot == null)
//            throw new RpcException(new Status(StatusCode.InvalidArgument, error ?? "Failed to create time slot"));

//        logger.LogDebug("Created time slot {Id} for business {BusinessId}", slot.Id, request.BusinessId);
//        return ToDto(slot);
//    }

//    public override async Task<TimeSlotGrpc.TimeSlotDto> UpdateTimeSlot(TimeSlotGrpc.UpdateTimeSlotRequest request, ServerCallContext context)
//    {
//        var (slot, error) = await slots.UpdateAsync(
//            request.Id, request.BusinessId,
//            request.ServiceId,
//            request.UserId,
//            request.DayOfWeek >= 0 ? (DayOfWeek?)request.DayOfWeek : null,
//            TryParseTime(request.StartTime),
//            TryParseTime(request.EndTime),
//            request.SlotDurationMinutes > 0 ? request.SlotDurationMinutes : null,
//            request.MaxConcurrentBookings > 0 ? request.MaxConcurrentBookings : null,
//            request.IsActive,
//            context.CancellationToken);

//        if (slot == null)
//            throw new RpcException(new Status(StatusCode.NotFound, error ?? "Time slot not found"));

//        return ToDto(slot);
//    }

//    public override async Task<TimeSlotGrpc.DeleteTimeSlotResponse> DeleteTimeSlot(TimeSlotGrpc.DeleteTimeSlotRequest request, ServerCallContext context)
//    {
//        var success = await slots.DeleteAsync(request.Id, request.BusinessId, context.CancellationToken);
//        return new TimeSlotGrpc.DeleteTimeSlotResponse
//        {
//            Success = success,
//            Message = success ? "Time slot deleted" : "Time slot not found"
//        };
//    }

//    #region Helpers

//    private async Task<BookingIntegrationConfig> GetBookingConfigAsync(int businessId, CancellationToken ct)
//    {
//        try
//        {
//            var response = await integrationClient.GetInstanceAsync(
//                new GetInstanceRequest { BusinessId = businessId.ToString(), IntegrationKey = "Booking" },
//                cancellationToken: ct);

//            if (!string.IsNullOrEmpty(response.Configuration))
//                return JsonSerializer.Deserialize<BookingIntegrationConfig>(response.Configuration) ?? new();
//        }
//        catch (RpcException ex) when (ex.StatusCode == StatusCode.NotFound)
//        {
//            logger.LogDebug("No booking config for business {BusinessId}, using defaults", businessId);
//        }
//        return new BookingIntegrationConfig();
//    }

//    private static TimeSlotGrpc.TimeSlotDto ToDto(TimeSlot t) => new()
//    {
//        Id = t.Id,
//        BusinessId = t.BusinessId,
//        ServiceId = t.ServiceId ?? 0,
//        DayOfWeek = (int)t.DayOfWeek,
//        StartTime = t.StartTime.ToString("HH:mm"),
//        EndTime = t.EndTime.ToString("HH:mm"),
//        SlotDurationMinutes = t.SlotDurationMinutes,
//        MaxConcurrentBookings = t.MaxConcurrentBookings,
//        IsActive = t.IsActive,
//        Found = true,
//        UserId = t.UserId ?? 0,
//        UserName = "" // TODO: Fetch user name from Core service if needed
//    };

//    private static DateOnly ParseDate(string value)
//    {
//        if (!DateOnly.TryParse(value, out var date))
//            throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid date format. Use YYYY-MM-DD."));
//        return date;
//    }

//    private static TimeOnly ParseTime(string value, string fieldName)
//    {
//        if (!TimeOnly.TryParse(value, out var time))
//            throw new RpcException(new Status(StatusCode.InvalidArgument, $"Invalid {fieldName} format. Use HH:mm."));
//        return time;
//    }

//    private static TimeOnly? TryParseTime(string? value) =>
//        !string.IsNullOrEmpty(value) && TimeOnly.TryParse(value, out var t) ? t : null;

//    private static TimeZoneInfo GetTimezone(string? timezone)
//    {
//        if (string.IsNullOrEmpty(timezone)) return TimeZoneInfo.Utc;
//        try { return TimeZoneInfo.FindSystemTimeZoneById(timezone); }
//        catch (TimeZoneNotFoundException)
//        {
//            throw new RpcException(new Status(StatusCode.InvalidArgument, $"Invalid timezone: {timezone}"));
//        }
//    }

//    #endregion
//}

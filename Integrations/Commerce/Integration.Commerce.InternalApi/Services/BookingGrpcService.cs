//using Grpc.Core;
//using System.Text.Json;
//using VatanAI.Integrations.Commerce.Entity.Entities;
//using VatanAI.Integrations.Commerce.Service.Services;
//using VatanAI.Shared.Common.Integrations;
//using VatanAI.Shared.Common.VatanAIApplication.Enums.Integrations;
//using VatanAI.Shared.Grpc.Core;
//using VatanAI.Shared.Grpc.Integrations.Booking;
//using EntityAppointmentStatus = VatanAI.Integrations.Commerce.Entity.Entities.AppointmentStatus;
//using GrpcAppointmentStatus = VatanAI.Shared.Grpc.Integrations.Booking.AppointmentStatus;

//namespace VatanAI.Integrations.Commerce.InternalApi.Services;

///// <summary>
///// gRPC service for booking operations
///// </summary>
//public class BookingGrpcService(
//    AppointmentService appointments,
//    AvailabilityService availability,
//    ServiceCatalogService services,
//    CustomerService.CustomerServiceClient customerClient,
//    IntegrationInstance.IntegrationInstanceClient integrationClient,
//    ILogger<BookingGrpcService> logger) : BookingGrpc.BookingGrpcBase
//{
//    public override async Task<AppointmentDto> CreateAppointment(CreateAppointmentRequest request, ServerCallContext context)
//    {
//        var ct = context.CancellationToken;
//        var config = await GetBookingConfigAsync(request.BusinessId, ct);

//        var service = await services.GetByIdAsync(request.ServiceId, request.BusinessId, ct)
//            ?? throw new RpcException(new Status(StatusCode.NotFound, "Service not found"));

//        if (!service.IsBookable)
//            throw new RpcException(new Status(StatusCode.FailedPrecondition, "Service is not bookable"));

//        var scheduledAt = ParseUtcDateTime(request.ScheduledAt);

//        var validation = availability.ValidateBooking(scheduledAt, config);
//        if (!validation.IsValid)
//            throw new RpcException(new Status(StatusCode.FailedPrecondition, validation.ErrorMessage!));

//        var preferredUserId = request.AssignedUserId > 0 ? request.AssignedUserId : (int?)null;

//        if (!await availability.IsSlotAvailableAsync(request.BusinessId, request.ServiceId, scheduledAt, service.DurationMinutes, preferredUserId, ct: ct))
//            throw new RpcException(new Status(StatusCode.FailedPrecondition, "Time slot not available"));

//        var channel = BookingEnumExtensions.ParseChannel(request.Channel);

//        // AssignedUsername comes from the request (set by caller who knows the staff name)
//        var assignedUsername = !string.IsNullOrEmpty(request.AssignedUsername) ? request.AssignedUsername : null;

//        var appointment = await appointments.CreateAsync(
//            request.BusinessId, request.CustomerId, request.ServiceId,
//            scheduledAt, service.DurationMinutes, channel,
//            config.RequireConfirmation, request.CustomerNote,
//            preferredUserId, assignedUsername, ct);

//        return await ToDtoAsync(appointment, request.BusinessId, ct);
//    }

//    public override async Task<AppointmentDto> GetAppointment(GetAppointmentRequest request, ServerCallContext context)
//    {
//        var appointment = await appointments.GetByIdAsync(request.Id, request.BusinessId, context.CancellationToken);
//        return appointment == null
//            ? new AppointmentDto { Found = false }
//            : await ToDtoAsync(appointment, request.BusinessId, context.CancellationToken);
//    }

//    public override async Task<GetAppointmentsResponse> GetCustomerAppointments(GetCustomerAppointmentsRequest request, ServerCallContext context)
//    {
//        var (items, total) = await appointments.GetCustomerAppointmentsAsync(
//            request.BusinessId, request.CustomerId, request.UpcomingOnly,
//            NormalizePage(request.Page), NormalizePageSize(request.PageSize),
//            context.CancellationToken);

//        return await BuildAppointmentsResponse(items, total, request.BusinessId, request.Page, request.PageSize, context.CancellationToken);
//    }

//    public override async Task<GetAppointmentsResponse> GetBusinessAppointments(GetBusinessAppointmentsRequest request, ServerCallContext context)
//    {
//        var (items, total) = await appointments.GetBusinessAppointmentsAsync(
//            request.BusinessId,
//            TryParseUtcDateTime(request.DateFrom),
//            TryParseUtcDateTime(request.DateTo)?.AddDays(1),
//            request.ServiceId > 0 ? request.ServiceId : null,
//            request.Status >= 0 ? (EntityAppointmentStatus)request.Status : null,
//            NormalizePage(request.Page), NormalizePageSize(request.PageSize),
//            context.CancellationToken);

//        return await BuildAppointmentsResponse(items, total, request.BusinessId, request.Page, request.PageSize, context.CancellationToken);
//    }

//    public override async Task<AppointmentDto> RescheduleAppointment(RescheduleAppointmentRequest request, ServerCallContext context)
//    {
//        var ct = context.CancellationToken;

//        var appointment = await appointments.GetByIdAsync(request.Id, request.BusinessId, ct)
//            ?? throw new RpcException(new Status(StatusCode.NotFound, "Appointment not found"));

//        var config = await GetBookingConfigAsync(request.BusinessId, ct);
//        var newScheduledAt = ParseUtcDateTime(request.NewScheduledAt);

//        var validation = availability.ValidateReschedule(appointment, newScheduledAt, config, request.ByCustomer);
//        if (!validation.IsValid)
//            throw new RpcException(new Status(StatusCode.FailedPrecondition, validation.ErrorMessage!));

//        var service = await services.GetByIdAsync(appointment.ServiceId, request.BusinessId, ct)
//            ?? throw new RpcException(new Status(StatusCode.NotFound, "Service not found"));

//        if (!await availability.IsSlotAvailableAsync(request.BusinessId, appointment.ServiceId, newScheduledAt, service.DurationMinutes, appointment.AssignedUserId, request.Id, ct))
//            throw new RpcException(new Status(StatusCode.FailedPrecondition, "Time slot not available"));

//        var updated = await appointments.RescheduleAsync(request.Id, request.BusinessId, newScheduledAt, service.DurationMinutes, request.ByCustomer, ct);
//        return await ToDtoAsync(updated!, request.BusinessId, ct);
//    }

//    public override async Task<CancelAppointmentResponse> CancelAppointment(CancelAppointmentRequest request, ServerCallContext context)
//    {
//        var ct = context.CancellationToken;

//        var appointment = await appointments.GetByIdAsync(request.Id, request.BusinessId, ct);
//        if (appointment == null)
//            return new CancelAppointmentResponse { Success = false, Message = "Appointment not found" };

//        var config = await GetBookingConfigAsync(request.BusinessId, ct);
//        var validation = availability.ValidateCancellation(appointment, config, request.ByCustomer);
//        if (!validation.IsValid)
//            return new CancelAppointmentResponse { Success = false, Message = validation.ErrorMessage };

//        var canceled = await appointments.CancelAsync(request.Id, request.BusinessId, request.Reason, request.ByCustomer, ct);

//        return new CancelAppointmentResponse
//        {
//            Success = canceled != null,
//            Message = canceled != null ? "Appointment canceled" : "Failed to cancel",
//            Appointment = canceled != null ? await ToDtoAsync(canceled, request.BusinessId, ct) : null
//        };
//    }

//    public override async Task<AppointmentDto> ConfirmAppointment(ConfirmAppointmentRequest request, ServerCallContext context)
//    {
//        var confirmed = await appointments.ConfirmAsync(request.Id, request.BusinessId, request.BusinessNote, context.CancellationToken)
//            ?? throw new RpcException(new Status(StatusCode.FailedPrecondition, "Cannot confirm appointment"));
//        return await ToDtoAsync(confirmed, request.BusinessId, context.CancellationToken);
//    }

//    public override async Task<AppointmentDto> MarkNoShow(MarkNoShowRequest request, ServerCallContext context)
//    {
//        var marked = await appointments.MarkNoShowAsync(request.Id, request.BusinessId, request.Note, context.CancellationToken)
//            ?? throw new RpcException(new Status(StatusCode.FailedPrecondition, "Cannot mark as no-show"));
//        return await ToDtoAsync(marked, request.BusinessId, context.CancellationToken);
//    }

//    public override async Task<AppointmentDto> CompleteAppointment(CompleteAppointmentRequest request, ServerCallContext context)
//    {
//        var completed = await appointments.CompleteAsync(request.Id, request.BusinessId, request.BusinessNote, context.CancellationToken)
//            ?? throw new RpcException(new Status(StatusCode.FailedPrecondition, "Cannot complete appointment"));
//        return await ToDtoAsync(completed, request.BusinessId, context.CancellationToken);
//    }

//    public override async Task<BookingConfigDto> GetBookingConfig(GetBookingConfigRequest request, ServerCallContext context)
//    {
//        var config = await GetBookingConfigAsync(request.BusinessId, context.CancellationToken);
//        return new BookingConfigDto
//        {
//            RequireConfirmation = config.RequireConfirmation,
//            AllowCustomerCancellation = config.AllowClientCancellation,
//            CancellationWindowHours = config.CancellationWindowHours,
//            AllowCustomerReschedule = config.AllowClientReschedule,
//            MaxAdvanceBookingDays = config.MaxAdvanceBookingDays,
//            MinAdvanceBookingHours = config.MinAdvanceBookingHours,
//            Timezone = config.Timezone,
//            SendReminders = config.SendReminders,
//            ReminderHoursBefore = config.ReminderHoursBefore,
//            Found = true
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

//    private async Task<AppointmentDto> ToDtoAsync(Appointment appointment, int businessId, CancellationToken ct)
//    {
//        // Fetch customer from CRM service via gRPC
//        string customerName = "", customerPhone = "";
//        try
//        {
//            var customerResponse = await customerClient.GetCustomerAsync(
//                new GetCustomerRequest { Id = appointment.CustomerId, BusinessId = businessId },
//                cancellationToken: ct);
//            if (customerResponse.Found)
//            {
//                customerName = customerResponse.Name;
//                customerPhone = customerResponse.PhoneNumber;
//            }
//        }
//        catch (RpcException ex)
//        {
//            logger.LogWarning(ex, "Failed to fetch customer {CustomerId} from CRM", appointment.CustomerId);
//        }

//        var service = await services.GetByIdAsync(appointment.ServiceId, businessId, ct);

//        return new AppointmentDto
//        {
//            Id = appointment.Id,
//            BusinessId = appointment.BusinessId,
//            CustomerId = appointment.CustomerId,
//            ServiceId = appointment.ServiceId,
//            AssignedUserId = appointment.AssignedUserId ?? 0,
//            AssignedUsername = appointment.AssignedUsername ?? "",
//            ScheduledAt = appointment.ScheduledAt.ToString("O"),
//            EndAt = appointment.EndAt.ToString("O"),
//            Status = (GrpcAppointmentStatus)appointment.Status,
//            CustomerNote = appointment.CustomerNote ?? "",
//            BusinessNote = appointment.BusinessNote ?? "",
//            CancellationReason = appointment.CancellationReason ?? "",
//            Channel = appointment.Channel.ToLowerString(),
//            CreatedAt = appointment.CreatedAt.ToString("O"),
//            ConfirmedAt = appointment.ConfirmedAt?.ToString("O") ?? "",
//            CanceledAt = appointment.CanceledAt?.ToString("O") ?? "",
//            Found = true,
//            CustomerName = customerName,
//            CustomerPhone = customerPhone,
//            ServiceName = service?.Name ?? "",
//            ServiceDurationMinutes = service?.DurationMinutes ?? 0,
//            AiSummary = appointment.AiSummary ?? ""
//        };
//    }

//    private async Task<GetAppointmentsResponse> BuildAppointmentsResponse(
//        List<Appointment> items, int total, int businessId, int page, int pageSize, CancellationToken ct)
//    {
//        var response = new GetAppointmentsResponse
//        {
//            TotalCount = total,
//            Page = NormalizePage(page),
//            PageSize = NormalizePageSize(pageSize)
//        };

//        foreach (var item in items)
//            response.Appointments.Add(await ToDtoAsync(item, businessId, ct));

//        return response;
//    }

//    private static DateTime ParseUtcDateTime(string value)
//    {
//        if (!DateTime.TryParse(value, out var dt))
//            throw new RpcException(new Status(StatusCode.InvalidArgument, "Invalid date/time format"));
//        return DateTime.SpecifyKind(dt, DateTimeKind.Utc);
//    }

//    private static DateTime? TryParseUtcDateTime(string? value)
//    {
//        if (string.IsNullOrEmpty(value) || !DateTime.TryParse(value, out var dt)) return null;
//        return DateTime.SpecifyKind(dt, DateTimeKind.Utc);
//    }

//    private static int NormalizePage(int page) => page > 0 ? page : 1;
//    private static int NormalizePageSize(int size) => size > 0 ? size : 20;

//    #endregion
//}

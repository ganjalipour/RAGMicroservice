using MassTransit;
using Microsoft.Extensions.Logging;
using VatanAI.Shared.Common.VatanAIApplication.Enums.Integrations;
using VatanAI.Shared.Events.Integrations.Booking;

namespace VatanAI.Integrations.Commerce.Service.Services;

/// <summary>
/// Service for managing appointments. Handles CRUD operations and publishes domain events.
/// </summary>
public class AppointmentService(
    CommerceDbContext db,
    IPublishEndpoint bus,
    ILogger<AppointmentService> logger)
{
    private static readonly AppointmentStatus[] ModifiableStatuses =
        [AppointmentStatus.PendingConfirmation, AppointmentStatus.Confirmed];

    #region Create

    public async Task<Appointment> CreateAsync(
        int businessId, int customerId, int serviceId,
        DateTime scheduledAt, int durationMinutes, BookingChannel channel,
        bool requireConfirmation, string? customerNote = null,
        int? assignedUserId = null, string? assignedUsername = null,
        CancellationToken ct = default)
    {
        var endAt = scheduledAt.AddMinutes(durationMinutes);
        var appointment = new Appointment(businessId, customerId, serviceId, scheduledAt, endAt, channel, requireConfirmation)
        {
            CustomerNote = customerNote,
            AssignedUserId = assignedUserId,
            AssignedUsername = assignedUsername
        };

        db.Appointments.Add(appointment);
        await db.SaveChangesAsync(ct);

        logger.LogInformation("Created appointment {Id} for customer {CustomerId}", appointment.Id, customerId);

        await PublishEventAsync(appointment, new AppointmentCreatedEvent
        {
            EndAt = endAt,
            Channel = channel,
            RequiresConfirmation = requireConfirmation,
            ServiceDurationMinutes = durationMinutes,
            AssignedUserId = assignedUserId
        }, ct);

        return appointment;
    }

    #endregion

    #region Read

    public Task<Appointment?> GetByIdAsync(int id, int businessId, CancellationToken ct = default) =>
        db.Appointments.FirstOrDefaultAsync(a => a.Id == id && a.BusinessId == businessId, ct);

    public async Task<(List<Appointment> Items, int Total)> GetCustomerAppointmentsAsync(
        int businessId, int customerId, bool upcomingOnly = false,
        int page = 1, int pageSize = 20, CancellationToken ct = default)
    {
        var query = db.Appointments.Where(a => a.BusinessId == businessId && a.CustomerId == customerId);

        if (upcomingOnly)
            query = query.Where(a => a.ScheduledAt > DateTime.UtcNow && ModifiableStatuses.Contains(a.Status));

        return await PaginateAsync(query.OrderByDescending(a => a.ScheduledAt), page, pageSize, ct);
    }

    public async Task<(List<Appointment> Items, int Total)> GetBusinessAppointmentsAsync(
        int businessId, DateTime? dateFrom = null, DateTime? dateTo = null,
        int? serviceId = null, AppointmentStatus? status = null,
        int page = 1, int pageSize = 20, CancellationToken ct = default)
    {
        var query = db.Appointments.Where(a => a.BusinessId == businessId);

        if (dateFrom.HasValue) query = query.Where(a => a.ScheduledAt >= dateFrom.Value);
        if (dateTo.HasValue) query = query.Where(a => a.ScheduledAt <= dateTo.Value);
        if (serviceId.HasValue) query = query.Where(a => a.ServiceId == serviceId.Value);
        if (status.HasValue) query = query.Where(a => a.Status == status.Value);

        return await PaginateAsync(query.OrderBy(a => a.ScheduledAt), page, pageSize, ct);
    }

    public async Task<List<Appointment>> GetBookedAppointmentsForRangeAsync(
        int businessId, int? serviceId, DateTime start, DateTime end,
        int? userId = null, CancellationToken ct = default)
    {
        var query = db.Appointments.Where(a =>
            a.BusinessId == businessId &&
            ModifiableStatuses.Contains(a.Status) &&
            a.ScheduledAt < end &&
            a.EndAt > start);

        if (serviceId.HasValue)
            query = query.Where(a => a.ServiceId == serviceId.Value);

        if (userId.HasValue)
            query = query.Where(a => a.AssignedUserId == userId.Value);

        return await query.ToListAsync(ct);
    }

    #endregion

    #region Update

    public async Task<Appointment?> RescheduleAsync(
        int id, int businessId, DateTime newScheduledAt, int durationMinutes, bool byCustomer,
        CancellationToken ct = default)
    {
        var appointment = await GetModifiableAsync(id, businessId, ct);
        if (appointment == null) return null;

        var previousTime = appointment.ScheduledAt;
        appointment.ScheduledAt = newScheduledAt;
        appointment.EndAt = newScheduledAt.AddMinutes(durationMinutes);
        await db.SaveChangesAsync(ct);

        logger.LogInformation("Rescheduled appointment {Id} from {Old} to {New}", id, previousTime, newScheduledAt);

        await PublishEventAsync(appointment, new AppointmentRescheduledEvent
        {
            PreviousScheduledAt = previousTime,
            NewEndAt = appointment.EndAt,
            RescheduledByCustomer = byCustomer
        }, ct);

        return appointment;
    }

    public async Task<Appointment?> ConfirmAsync(
        int id, int businessId, string? businessNote = null, CancellationToken ct = default)
    {
        var appointment = await GetByIdAsync(id, businessId, ct);
        if (appointment?.Status != AppointmentStatus.PendingConfirmation)
        {
            logger.LogWarning("Cannot confirm appointment {Id} - invalid status", id);
            return null;
        }

        appointment.Status = AppointmentStatus.Confirmed;
        appointment.ConfirmedAt = DateTime.UtcNow;
        if (businessNote != null) appointment.BusinessNote = businessNote;
        await db.SaveChangesAsync(ct);

        logger.LogInformation("Confirmed appointment {Id}", id);

        await PublishEventAsync(appointment, new AppointmentConfirmedEvent
        {
            EndAt = appointment.EndAt
        }, ct);

        return appointment;
    }

    public async Task<Appointment?> CancelAsync(
        int id, int businessId, string? reason, bool byCustomer, CancellationToken ct = default)
    {
        var appointment = await GetModifiableAsync(id, businessId, ct);
        if (appointment == null) return null;

        appointment.Status = AppointmentStatus.Canceled;
        appointment.CancellationReason = reason;
        appointment.CanceledAt = DateTime.UtcNow;
        await db.SaveChangesAsync(ct);

        logger.LogInformation("Canceled appointment {Id}, byCustomer={ByCustomer}", id, byCustomer);

        await PublishEventAsync(appointment, new AppointmentCanceledEvent
        {
            CancellationReason = reason,
            CanceledByCustomer = byCustomer
        }, ct);

        return appointment;
    }

    public async Task<Appointment?> MarkNoShowAsync(
        int id, int businessId, string? note = null, CancellationToken ct = default)
    {
        var appointment = await GetConfirmedAsync(id, businessId, ct);
        if (appointment == null) return null;

        appointment.Status = AppointmentStatus.NoShow;
        if (note != null) appointment.BusinessNote = note;
        await db.SaveChangesAsync(ct);

        logger.LogInformation("Marked appointment {Id} as no-show", id);

        await PublishEventAsync(appointment, new AppointmentNoShowEvent(), ct);

        return appointment;
    }

    public async Task<Appointment?> CompleteAsync(
        int id, int businessId, string? businessNote = null, CancellationToken ct = default)
    {
        var appointment = await GetConfirmedAsync(id, businessId, ct);
        if (appointment == null) return null;

        appointment.Status = AppointmentStatus.Completed;
        if (businessNote != null) appointment.BusinessNote = businessNote;
        await db.SaveChangesAsync(ct);

        logger.LogInformation("Completed appointment {Id}", id);

        await PublishEventAsync(appointment, new AppointmentCompletedEvent(), ct);

        return appointment;
    }

    #endregion

    #region Helpers

    private async Task<Appointment?> GetModifiableAsync(int id, int businessId, CancellationToken ct)
    {
        var appointment = await GetByIdAsync(id, businessId, ct);
        if (appointment == null || !ModifiableStatuses.Contains(appointment.Status))
        {
            logger.LogWarning("Appointment {Id} not found or not modifiable (status={Status})", id, appointment?.Status);
            return null;
        }
        return appointment;
    }

    private async Task<Appointment?> GetConfirmedAsync(int id, int businessId, CancellationToken ct)
    {
        var appointment = await GetByIdAsync(id, businessId, ct);
        if (appointment?.Status != AppointmentStatus.Confirmed)
        {
            logger.LogWarning("Appointment {Id} not found or not confirmed", id);
            return null;
        }
        return appointment;
    }

    /// <summary>
    /// Populates base event properties from appointment and publishes
    /// </summary>
    private async Task PublishEventAsync<TEvent>(Appointment appointment, TEvent evt, CancellationToken ct)
        where TEvent : AppointmentEventBase
    {
        evt.AppointmentId = appointment.Id;
        evt.BusinessId = appointment.BusinessId;
        evt.CustomerId = appointment.CustomerId;
        evt.ServiceId = appointment.ServiceId;
        evt.ScheduledAt = appointment.ScheduledAt;
        evt.OccurredAt = DateTime.UtcNow;

        await bus.Publish(evt, ct);
    }

    private static async Task<(List<Appointment> Items, int Total)> PaginateAsync(
        IQueryable<Appointment> query, int page, int pageSize, CancellationToken ct)
    {
        var total = await query.CountAsync(ct);
        var items = await query
            .Skip((Math.Max(1, page) - 1) * Math.Clamp(pageSize, 1, 100))
            .Take(Math.Clamp(pageSize, 1, 100))
            .ToListAsync(ct);
        return (items, total);
    }

    #endregion
}

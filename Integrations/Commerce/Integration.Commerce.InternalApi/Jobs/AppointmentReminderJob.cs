using Grpc.Core;
using MassTransit;
using Microsoft.EntityFrameworkCore;
using Quartz;
using VatanAI.Integrations.Commerce.Data;
using VatanAI.Integrations.Commerce.Entity.Entities;
using VatanAI.Shared.Common.VatanAIApplication.Enums.Integrations;
using VatanAI.Shared.Events.Integrations.Booking;
using VatanAI.Shared.Grpc.Core;

namespace VatanAI.Integrations.Commerce.InternalApi.Jobs;

/// <summary>
/// Quartz job that runs periodically to check for appointments needing reminders.
/// Publishes AppointmentReminderEvent for confirmation, 24h, and 2h reminders.
/// </summary>
[DisallowConcurrentExecution]
public class AppointmentReminderJob(
    CommerceDbContext db,
    CustomerService.CustomerServiceClient customerClient,
    IPublishEndpoint bus,
    ILogger<AppointmentReminderJob> logger) : IJob
{
    private const int LookAheadHours = 25;

    public async Task Execute(IJobExecutionContext context)
    {
        logger.LogInformation("Starting appointment reminder job");
        var ct = context.CancellationToken;
        var now = DateTime.UtcNow;

        try
        {
            var appointments = await GetUpcomingAppointmentsAsync(now, ct);
            logger.LogInformation("Found {Count} upcoming appointments to check", appointments.Count);

            foreach (var appointment in appointments)
            {
                await ProcessRemindersAsync(appointment, now, ct);
            }

            await db.SaveChangesAsync(ct);
            logger.LogInformation("Appointment reminder job completed");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error in appointment reminder job");
            throw;
        }
    }

    private Task<List<Appointment>> GetUpcomingAppointmentsAsync(DateTime now, CancellationToken ct) =>
        db.Appointments
            .Include(a => a.Service)
            .Where(a => a.Status == AppointmentStatus.Confirmed || a.Status == AppointmentStatus.PendingConfirmation)
            .Where(a => a.ScheduledAt > now && a.ScheduledAt <= now.AddHours(LookAheadHours))
            .ToListAsync(ct);

    private async Task ProcessRemindersAsync(Appointment appointment, DateTime now, CancellationToken ct)
    {
        var hoursUntil = (appointment.ScheduledAt - now).TotalHours;

        // Confirmation: send immediately for confirmed appointments that haven't received one
        if (ShouldSendConfirmation(appointment))
        {
            await PublishReminderAsync(appointment, ReminderType.Confirmation, ct);
            appointment.ConfirmationSentAt = now;
        }

        // 24h reminder: between 2-25 hours before
        if (ShouldSend24hReminder(appointment, hoursUntil))
        {
            await PublishReminderAsync(appointment, ReminderType.Hours24, ct);
            appointment.Reminder24hSentAt = now;
        }

        // 2h reminder: between 0-2.5 hours before
        if (ShouldSend2hReminder(appointment, hoursUntil))
        {
            await PublishReminderAsync(appointment, ReminderType.Hours2, ct);
            appointment.Reminder2hSentAt = now;
        }
    }

    private static bool ShouldSendConfirmation(Appointment a) =>
        a.ConfirmationSentAt == null && a.Status == AppointmentStatus.Confirmed;

    private static bool ShouldSend24hReminder(Appointment a, double hoursUntil) =>
        a.Reminder24hSentAt == null && hoursUntil is <= LookAheadHours and > 2;

    private static bool ShouldSend2hReminder(Appointment a, double hoursUntil) =>
        a.Reminder2hSentAt == null && hoursUntil is <= 2.5 and > 0;

    private async Task PublishReminderAsync(Appointment appointment, ReminderType type, CancellationToken ct)
    {
        logger.LogInformation("Sending {Type} reminder for appointment {Id}", type, appointment.Id);

        var contact = await GetCustomerContactAsync(appointment, ct);
        var preferredChannel = appointment.Channel.GetCrossChannel();

        var evt = new AppointmentReminderEvent
        {
            AppointmentId = appointment.Id,
            BusinessId = appointment.BusinessId,
            CustomerId = appointment.CustomerId,
            ServiceId = appointment.ServiceId,
            ScheduledAt = appointment.ScheduledAt,
            ReminderType = type,
            BookedVia = appointment.Channel,
            PreferredChannel = preferredChannel,
            CustomerContact = contact,
            CustomerName = contact?.Name,
            CustomerPhone = contact?.Phone,
            CustomerEmail = contact?.Email,
            ServiceName = appointment.Service?.Name,
            BusinessTimezone = "Europe/Vienna" // TODO: Get from business settings
        };

        await bus.Publish(evt, ct);
        logger.LogInformation("Published {Type} reminder for appointment {Id} via {Channel}",
            type, appointment.Id, preferredChannel);
    }

    private async Task<CustomerContactInfo?> GetCustomerContactAsync(Appointment appointment, CancellationToken ct)
    {
        try
        {
            var customer = await customerClient.GetCustomerAsync(
                new GetCustomerRequest { Id = appointment.CustomerId, BusinessId = appointment.BusinessId },
                cancellationToken: ct);

            if (!customer.Found) return null;

            return new CustomerContactInfo
            {
                Name = customer.Name,
                Phone = customer.PhoneNumber,
                Email = customer.Email,
                TelegramId = customer.TelegramUserId,
                WhatsAppId = customer.WhatsappId,
                PreferredLanguage = "en", // TODO: Get from customer settings
                Timezone = customer.Timezone
            };
        }
        catch (RpcException ex)
        {
            logger.LogWarning(ex, "Failed to fetch customer {CustomerId} from CRM", appointment.CustomerId);
            return null;
        }
    }
}

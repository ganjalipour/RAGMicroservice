using MassTransit;
using System.Collections.Concurrent;
using VatanAI.Shared.Events.Integrations.AI;
using VatanAI.Shared.Grpc.Integrations.AI;

namespace VatanAI.Integration.WhatsApp.Services;

/// <summary>
/// Tracks active WhatsApp sessions for timeout detection and lead capture.
/// Sessions are considered ended after 30 minutes of inactivity.
/// </summary>
public interface ISessionTrackingService
{
    /// <summary>
    /// Update session activity - called on every message
    /// </summary>
    Task UpdateActivityAsync(int businessId, string whatsAppId, string? customerName = null, string? channel = null);

    /// <summary>
    /// Check and publish events for timed out sessions
    /// </summary>
    Task ProcessTimedOutSessionsAsync(CancellationToken ct);

    /// <summary>
    /// End a session manually (e.g., on hand-off)
    /// </summary>
    Task EndSessionAsync(int businessId, string whatsAppId, string reason, CancellationToken ct = default);
}

public class SessionTrackingService : ISessionTrackingService
{
    private readonly ConcurrentDictionary<string, ActiveSession> _sessions = new();
    private readonly ChatHistory.ChatHistoryClient _chatHistoryClient;
    private readonly IBus _bus;
    private readonly ILogger<SessionTrackingService> _logger;

    /// <summary>
    /// Session timeout in minutes
    /// </summary>
    private const int SessionTimeoutMinutes = 30;

    public SessionTrackingService(
        ChatHistory.ChatHistoryClient chatHistoryClient,
        IBus bus,
        ILogger<SessionTrackingService> logger)
    {
        _chatHistoryClient = chatHistoryClient;
        _bus = bus;
        _logger = logger;
    }

    public Task UpdateActivityAsync(int businessId, string whatsAppId, string? customerName = null, string? channel = null)
    {
        var key = GetSessionKey(businessId, whatsAppId);
        var now = DateTime.UtcNow;

        _sessions.AddOrUpdate(
            key,
            // Add new session
            _ => new ActiveSession
            {
                BusinessId = businessId,
                WhatsAppId = whatsAppId,
                PhoneNumber = whatsAppId, // WhatsApp ID is the phone number
                CustomerName = customerName,
                SessionId = Guid.NewGuid().ToString("N"),
                StartedAt = now,
                LastActivityAt = now,
                MessageCount = 1
            },
            // Update existing session
            (_, existing) =>
            {
                existing.LastActivityAt = now;
                existing.MessageCount++;
                if (!string.IsNullOrEmpty(customerName) && string.IsNullOrEmpty(existing.CustomerName))
                    existing.CustomerName = customerName;
                return existing;
            });

        return Task.CompletedTask;
    }

    public async Task ProcessTimedOutSessionsAsync(CancellationToken ct)
    {
        var cutoff = DateTime.UtcNow.AddMinutes(-SessionTimeoutMinutes);
        var timedOutSessions = _sessions
            .Where(kvp => kvp.Value.LastActivityAt < cutoff)
            .ToList();

        foreach (var (key, session) in timedOutSessions)
        {
            try
            {
                await EndSessionInternalAsync(session, "timeout", ct);
                _sessions.TryRemove(key, out _);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing timed out session for {Key}", key);
            }
        }
    }

    public async Task EndSessionAsync(int businessId, string whatsAppId, string reason, CancellationToken ct = default)
    {
        var key = GetSessionKey(businessId, whatsAppId);

        if (_sessions.TryRemove(key, out var session))
        {
            await EndSessionInternalAsync(session, reason, ct);
        }
    }

    private async Task EndSessionInternalAsync(ActiveSession session, string reason, CancellationToken ct)
    {
        _logger.LogInformation(
            "Session ended for business {BusinessId}, WhatsApp {WhatsAppId}. Duration: {Duration}min, Messages: {Count}, Reason: {Reason}",
            session.BusinessId, session.WhatsAppId,
            (int)(session.LastActivityAt - session.StartedAt).TotalMinutes,
            session.MessageCount, reason);

        // Fetch transcript from chat history
        string? transcript = null;
        try
        {
            var historyResponse = await _chatHistoryClient.GetHistoryByTokensAsync(
                new GetHistoryByTokensRequest
                {
                    BusinessId = session.BusinessId.ToString(),
                    ExternalUserId = session.WhatsAppId,
                    Channel = "whatsapp",
                    MaxTokens = 8000  // Get more history for lead extraction
                }, cancellationToken: ct);

            if (historyResponse.Messages.Count > 0)
            {
                transcript = string.Join("\n\n",
                    historyResponse.Messages.Select(m => $"{m.Role}: {m.Content}"));
            }
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Failed to fetch transcript for session {SessionId}", session.SessionId);
        }

        // Publish session ended event for lead capture
        await _bus.Publish(new SessionEndedEvent
        {
            BusinessId = session.BusinessId,
            SessionId = session.SessionId,
            Channel = "whatsapp",
            ExternalUserId = session.WhatsAppId,
            CustomerName = session.CustomerName,
            PhoneNumber = session.PhoneNumber,
            Transcript = transcript,
            StartedAt = session.StartedAt,
            EndedAt = session.LastActivityAt,
            MessageCount = session.MessageCount,
            EndReason = reason
        }, ct);
    }

    private static string GetSessionKey(int businessId, string whatsAppId)
        => $"{businessId}:wa:{whatsAppId}";

    private class ActiveSession
    {
        public int BusinessId { get; set; }
        public string WhatsAppId { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? CustomerName { get; set; }
        public string SessionId { get; set; } = string.Empty;
        public DateTime StartedAt { get; set; }
        public DateTime LastActivityAt { get; set; }
        public int MessageCount { get; set; }
    }
}

/// <summary>
/// Background service that periodically checks for timed out sessions
/// </summary>
public class SessionTimeoutBackgroundService : BackgroundService
{
    private readonly IServiceProvider _serviceProvider;
    private readonly ILogger<SessionTimeoutBackgroundService> _logger;

    /// <summary>
    /// Check interval for timed out sessions
    /// </summary>
    private static readonly TimeSpan CheckInterval = TimeSpan.FromMinutes(5);

    public SessionTimeoutBackgroundService(
        IServiceProvider serviceProvider,
        ILogger<SessionTimeoutBackgroundService> logger)
    {
        _serviceProvider = serviceProvider;
        _logger = logger;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        _logger.LogInformation("WhatsApp session timeout background service started");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                await Task.Delay(CheckInterval, stoppingToken);

                using var scope = _serviceProvider.CreateScope();
                var sessionService = scope.ServiceProvider.GetRequiredService<ISessionTrackingService>();
                await sessionService.ProcessTimedOutSessionsAsync(stoppingToken);
            }
            catch (OperationCanceledException) when (stoppingToken.IsCancellationRequested)
            {
                // Expected during shutdown
                break;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in WhatsApp session timeout processing");
                // Continue running
            }
        }

        _logger.LogInformation("WhatsApp session timeout background service stopped");
    }
}

using Telegram.Bot;
using VatanAI.Integration.Telegram.Models;
using VatanAI.Shared.Events.Integrations.AI;

namespace VatanAI.Integration.Telegram.MessageBroker.Consumers;

/// <summary>
/// Consumes AI error events and notifies admin via Telegram.
/// </summary>
public class AIErrorEventConsumer(
    ITelegramBotClient botClient,
    TelegramSettings settings,
    ILogger<AIErrorEventConsumer> logger) : IConsumer<AIErrorEvent>
{
    public async Task Consume(ConsumeContext<AIErrorEvent> context)
    {
        var error = context.Message;

        logger.LogInformation("Received AI error event: Business={BusinessId}, Code={ErrorCode}",
            error.BusinessId, error.ErrorCode);

        if (settings.AdminNotifications.AdminGroupChatIds.Count == 0)
        {
            logger.LogDebug("No admin chat IDs configured, skipping notification");
            return;
        }

        // Send notification to admin group
        foreach (var adminChatId in settings.AdminNotifications.AdminGroupChatIds)
        {
            try
            {
                var message = FormatErrorNotification(error);
                await botClient.SendMessage(chatId: adminChatId, text: message);

                logger.LogInformation("Sent AI error notification to admin chat {ChatId}", adminChatId);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to send error notification to admin chat {ChatId}", adminChatId);
            }
        }
    }

    private static string FormatErrorNotification(AIErrorEvent error)
    {
        var icon = error.IsRecoverable ? "⚠️" : "🚨";
        var status = error.IsRecoverable ? "Recoverable" : "Critical";

        return $"""
            {icon} **AI Error Alert**
            
            📋 **Business ID:** {error.BusinessId}
            🔗 **Channel:** {error.Channel ?? "unknown"}
            ❌ **Error Code:** `{error.ErrorCode}`
            📝 **Message:** {error.ErrorMessage}
            🤖 **Provider:** {error.Provider ?? "unknown"}
            🕐 **Time:** {error.OccurredAt:yyyy-MM-dd HH:mm:ss} UTC
            📊 **Status:** {status}
            """;
    }
}

namespace VatanAI.Integration.Telegram.Models;

#region Settings

public class TelegramSettings
{
    public const string SectionName = "Telegram";
    public required string BotToken { get; set; }
    public required string WebhookUrl { get; set; }
    public string? SecretToken { get; set; }
    public AdminNotificationSettings AdminNotifications { get; set; } = new();

    /// <summary>
    /// Enable native multimodal processing (cost optimization).
    /// When true, audio/images are passed directly to AI providers that support native input,
    /// avoiding separate transcription/vision API calls.
    /// </summary>
    public bool UseNativeMultimodal { get; set; } = false;
}

public class AdminNotificationSettings
{
    public List<long> AdminGroupChatIds { get; set; } = [];
    public bool NotifyOnErrors { get; set; } = true;
    public bool NotifyOnNewUsers { get; set; } = true;
    public bool NotifyOnPayments { get; set; } = true;
}

#endregion

#region Requests

public class SendMessageRequest
{
    public required long ChatId { get; set; }
    public required string Text { get; set; }
    public string? ParseMode { get; set; }
    public bool DisableLinkPreview { get; set; }
    public bool DisableNotification { get; set; }
    public int? ReplyToMessageId { get; set; }
}

public class BroadcastMessageRequest
{
    public required List<long> ChatIds { get; set; }
    public required string Text { get; set; }
    public string? ParseMode { get; set; }
}

public class BusinessNotificationRequest
{
    public required int BusinessId { get; set; }
    public required string NotificationType { get; set; }
    public required string Message { get; set; }
    public Dictionary<string, string>? Data { get; set; }
}

public class AdminEventRequest
{
    public required string EventType { get; set; }
    public required string Title { get; set; }
    public required string Description { get; set; }
    public string Severity { get; set; } = "Info";
    public Dictionary<string, object>? Metadata { get; set; }
}

#endregion

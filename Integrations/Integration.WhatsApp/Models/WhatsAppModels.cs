using System.Text.Json.Serialization;

namespace VatanAI.Integration.WhatsApp.Models;

#region Webhook Models (Incoming)

/// <summary>
/// Root webhook payload from WhatsApp Cloud API
/// </summary>
public class WebhookPayload
{
    [JsonPropertyName("object")]
    public string Object { get; set; } = string.Empty;

    [JsonPropertyName("entry")]
    public List<WebhookEntry> Entry { get; set; } = [];
}

public class WebhookEntry
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("changes")]
    public List<WebhookChange> Changes { get; set; } = [];
}

public class WebhookChange
{
    [JsonPropertyName("value")]
    public WebhookValue Value { get; set; } = new();

    [JsonPropertyName("field")]
    public string Field { get; set; } = string.Empty;
}

public class WebhookValue
{
    [JsonPropertyName("messaging_product")]
    public string MessagingProduct { get; set; } = string.Empty;

    [JsonPropertyName("metadata")]
    public WebhookMetadata Metadata { get; set; } = new();

    [JsonPropertyName("contacts")]
    public List<WebhookContact>? Contacts { get; set; }

    [JsonPropertyName("messages")]
    public List<IncomingMessage>? Messages { get; set; }

    [JsonPropertyName("statuses")]
    public List<MessageStatus>? Statuses { get; set; }
}

public class WebhookMetadata
{
    [JsonPropertyName("display_phone_number")]
    public string DisplayPhoneNumber { get; set; } = string.Empty;

    [JsonPropertyName("phone_number_id")]
    public string PhoneNumberId { get; set; } = string.Empty;
}

public class WebhookContact
{
    [JsonPropertyName("profile")]
    public ContactProfile Profile { get; set; } = new();

    [JsonPropertyName("wa_id")]
    public string WaId { get; set; } = string.Empty;
}

public class ContactProfile
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;
}

public class IncomingMessage
{
    [JsonPropertyName("from")]
    public string From { get; set; } = string.Empty;

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("timestamp")]
    public string Timestamp { get; set; } = string.Empty;

    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("text")]
    public TextContent? Text { get; set; }

    [JsonPropertyName("image")]
    public MediaContent? Image { get; set; }

    [JsonPropertyName("audio")]
    public MediaContent? Audio { get; set; }

    [JsonPropertyName("video")]
    public MediaContent? Video { get; set; }

    [JsonPropertyName("document")]
    public DocumentContent? Document { get; set; }

    [JsonPropertyName("location")]
    public LocationContent? Location { get; set; }

    [JsonPropertyName("interactive")]
    public InteractiveReply? Interactive { get; set; }

    [JsonPropertyName("button")]
    public ButtonReply? Button { get; set; }

    [JsonPropertyName("context")]
    public MessageContext? Context { get; set; }
}

public class TextContent
{
    [JsonPropertyName("body")]
    public string Body { get; set; } = string.Empty;
}

public class MediaContent
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("mime_type")]
    public string MimeType { get; set; } = string.Empty;

    [JsonPropertyName("sha256")]
    public string Sha256 { get; set; } = string.Empty;

    [JsonPropertyName("caption")]
    public string? Caption { get; set; }
}

public class DocumentContent : MediaContent
{
    [JsonPropertyName("filename")]
    public string Filename { get; set; } = string.Empty;
}

public class LocationContent
{
    [JsonPropertyName("latitude")]
    public double Latitude { get; set; }

    [JsonPropertyName("longitude")]
    public double Longitude { get; set; }

    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("address")]
    public string? Address { get; set; }
}

public class InteractiveReply
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("button_reply")]
    public ButtonReplyContent? ButtonReply { get; set; }

    [JsonPropertyName("list_reply")]
    public ListReplyContent? ListReply { get; set; }
}

public class ButtonReplyContent
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;
}

public class ListReplyContent
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    public string? Description { get; set; }
}

public class ButtonReply
{
    [JsonPropertyName("payload")]
    public string Payload { get; set; } = string.Empty;

    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;
}

public class MessageContext
{
    [JsonPropertyName("from")]
    public string From { get; set; } = string.Empty;

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;
}

public class MessageStatus
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;

    [JsonPropertyName("timestamp")]
    public string Timestamp { get; set; } = string.Empty;

    [JsonPropertyName("recipient_id")]
    public string RecipientId { get; set; } = string.Empty;
}

#endregion

#region Outgoing Message Models

/// <summary>
/// Base message request for WhatsApp Cloud API
/// </summary>
public class SendMessageRequest
{
    [JsonPropertyName("messaging_product")]
    public string MessagingProduct { get; set; } = "whatsapp";

    [JsonPropertyName("recipient_type")]
    public string RecipientType { get; set; } = "individual";

    [JsonPropertyName("to")]
    public string To { get; set; } = string.Empty;

    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public TextMessage? Text { get; set; }

    [JsonPropertyName("interactive")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public InteractiveMessage? Interactive { get; set; }

    [JsonPropertyName("template")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public TemplateMessage? Template { get; set; }

    [JsonPropertyName("image")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public OutgoingMediaMessage? Image { get; set; }

    [JsonPropertyName("audio")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public OutgoingMediaMessage? Audio { get; set; }

    [JsonPropertyName("video")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public OutgoingMediaMessage? Video { get; set; }

    [JsonPropertyName("document")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public OutgoingDocumentMessage? Document { get; set; }

    [JsonPropertyName("context")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public ReplyContext? Context { get; set; }
}

public class TextMessage
{
    [JsonPropertyName("preview_url")]
    public bool PreviewUrl { get; set; } = false;

    [JsonPropertyName("body")]
    public string Body { get; set; } = string.Empty;
}

public class ReplyContext
{
    [JsonPropertyName("message_id")]
    public string MessageId { get; set; } = string.Empty;
}

public class OutgoingMediaMessage
{
    [JsonPropertyName("id")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Id { get; set; }

    [JsonPropertyName("link")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Link { get; set; }

    [JsonPropertyName("caption")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Caption { get; set; }
}

public class OutgoingDocumentMessage : OutgoingMediaMessage
{
    [JsonPropertyName("filename")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Filename { get; set; }
}

#endregion

#region Interactive Message Models

public class InteractiveMessage
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("header")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public InteractiveHeader? Header { get; set; }

    [JsonPropertyName("body")]
    public InteractiveBody Body { get; set; } = new();

    [JsonPropertyName("footer")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public InteractiveFooter? Footer { get; set; }

    [JsonPropertyName("action")]
    public InteractiveAction Action { get; set; } = new();
}

public class InteractiveHeader
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = "text";

    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; set; }

    [JsonPropertyName("image")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public OutgoingMediaMessage? Image { get; set; }
}

public class InteractiveBody
{
    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;
}

public class InteractiveFooter
{
    [JsonPropertyName("text")]
    public string Text { get; set; } = string.Empty;
}

public class InteractiveAction
{
    [JsonPropertyName("button")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Button { get; set; }

    [JsonPropertyName("buttons")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<InteractiveButton>? Buttons { get; set; }

    [JsonPropertyName("sections")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<InteractiveSection>? Sections { get; set; }
}

public class InteractiveButton
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = "reply";

    [JsonPropertyName("reply")]
    public InteractiveButtonReply Reply { get; set; } = new();
}

public class InteractiveButtonReply
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;
}

public class InteractiveSection
{
    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("rows")]
    public List<InteractiveSectionRow> Rows { get; set; } = [];
}

public class InteractiveSectionRow
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("description")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Description { get; set; }
}

#endregion

#region Template Message Models

public class TemplateMessage
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("language")]
    public TemplateLanguage Language { get; set; } = new();

    [JsonPropertyName("components")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<TemplateComponent>? Components { get; set; }
}

public class TemplateLanguage
{
    [JsonPropertyName("code")]
    public string Code { get; set; } = "en";
}

public class TemplateComponent
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("parameters")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public List<TemplateParameter>? Parameters { get; set; }
}

public class TemplateParameter
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = "text";

    [JsonPropertyName("text")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public string? Text { get; set; }
}

#endregion

#region API Response Models

public class SendMessageResponse
{
    [JsonPropertyName("messaging_product")]
    public string MessagingProduct { get; set; } = string.Empty;

    [JsonPropertyName("contacts")]
    public List<ResponseContact>? Contacts { get; set; }

    [JsonPropertyName("messages")]
    public List<ResponseMessage>? Messages { get; set; }
}

public class ResponseContact
{
    [JsonPropertyName("input")]
    public string Input { get; set; } = string.Empty;

    [JsonPropertyName("wa_id")]
    public string WaId { get; set; } = string.Empty;
}

public class ResponseMessage
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;
}

public class MediaUrlResponse
{
    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;

    [JsonPropertyName("mime_type")]
    public string MimeType { get; set; } = string.Empty;

    [JsonPropertyName("sha256")]
    public string Sha256 { get; set; } = string.Empty;

    [JsonPropertyName("file_size")]
    public long FileSize { get; set; }
}

public class WhatsAppErrorResponse
{
    [JsonPropertyName("error")]
    public WhatsAppError? Error { get; set; }
}

public class WhatsAppError
{
    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;

    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("code")]
    public int Code { get; set; }

    [JsonPropertyName("error_subcode")]
    public int ErrorSubcode { get; set; }

    [JsonPropertyName("fbtrace_id")]
    public string FbtraceId { get; set; } = string.Empty;
}

#endregion

#region Internal Models

/// <summary>
/// Parsed message for internal processing
/// </summary>
public record ParsedWhatsAppMessage
{
    public string MessageId { get; init; } = string.Empty;
    public string From { get; init; } = string.Empty;
    public string CustomerName { get; init; } = string.Empty;
    public string PhoneNumberId { get; init; } = string.Empty;
    public DateTime Timestamp { get; init; }
    public WhatsAppMessageType Type { get; init; }
    public string? TextContent { get; init; }
    public string? MediaId { get; init; }
    public string? MediaMimeType { get; init; }
    public string? Caption { get; init; }
    public string? InteractiveId { get; init; }
    public string? InteractiveTitle { get; init; }
    public LocationContent? Location { get; init; }
    public string? ReplyToMessageId { get; init; }
}

public enum WhatsAppMessageType
{
    Text,
    Image,
    Audio,
    Video,
    Document,
    Location,
    InteractiveButtonReply,
    InteractiveListReply,
    ButtonReply,
    Unknown
}

/// <summary>
/// WhatsApp business configuration with runtime settings
/// </summary>
public class WhatsAppBusinessConfig
{
    public int BusinessId { get; set; }
    public string PhoneNumberId { get; set; } = string.Empty;
    public string AccessToken { get; set; } = string.Empty;
    public string VerifyToken { get; set; } = string.Empty;

    /// <summary>
    /// WABA id from integration JSON (<c>whatsappBusinessAccountId</c>); optional webhook validation.
    /// </summary>
    public string? WhatsappBusinessAccountId { get; set; }

    /// <summary>
    /// From WhatsApp integration JSON (<c>enableAI</c>). Cached; refresh full config to change.
    /// </summary>
    public bool EnableAI { get; set; } = true;

    /// <summary>
    /// Effective flag: <see cref="EnableAI"/> and a Core AI integration instance are available.
    /// Refreshed on every <see cref="IWhatsAppConfigService.GetConfigAsync"/> call (even on cache hit).
    /// </summary>
    public bool AiEnabled { get; set; } = true;
    public string? SystemPrompt { get; set; }
    public string? BusinessName { get; set; }
}

#endregion

using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VatanAI.Integration.WhatsApp.Entities;

/// <summary>
/// Represents a single message in a WhatsApp conversation
/// </summary>
[Table("whatsapp_messages")]
public class WhatsAppMessage
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    /// <summary>
    /// Foreign key to the conversation
    /// </summary>
    [Column("conversation_id")]
    public int ConversationId { get; set; }

    /// <summary>
    /// Navigation property to conversation
    /// </summary>
    public WhatsAppConversation Conversation { get; set; } = null!;

    /// <summary>
    /// Direction of the message
    /// </summary>
    [Column("direction")]
    public MessageDirection Direction { get; set; }

    /// <summary>
    /// WhatsApp message ID (from API)
    /// </summary>
    [MaxLength(100)]
    [Column("whatsapp_message_id")]
    public string? WhatsAppMessageId { get; set; }

    /// <summary>
    /// Type of message
    /// </summary>
    [Column("message_type")]
    public WhatsAppMessageType MessageType { get; set; }

    /// <summary>
    /// Text content of the message
    /// </summary>
    [Column("content")]
    public string? Content { get; set; }

    /// <summary>
    /// Media ID if this is a media message
    /// </summary>
    [MaxLength(255)]
    [Column("media_id")]
    public string? MediaId { get; set; }

    /// <summary>
    /// Media MIME type
    /// </summary>
    [MaxLength(100)]
    [Column("media_mime_type")]
    public string? MediaMimeType { get; set; }

    /// <summary>
    /// Media URL (if downloaded and stored)
    /// </summary>
    [MaxLength(500)]
    [Column("media_url")]
    public string? MediaUrl { get; set; }

    /// <summary>
    /// Caption for media messages
    /// </summary>
    [MaxLength(1000)]
    [Column("caption")]
    public string? Caption { get; set; }

    /// <summary>
    /// Interactive action ID (for button/list replies)
    /// </summary>
    [MaxLength(255)]
    [Column("interactive_id")]
    public string? InteractiveId { get; set; }

    /// <summary>
    /// Interactive action title (for button/list replies)
    /// </summary>
    [MaxLength(255)]
    [Column("interactive_title")]
    public string? InteractiveTitle { get; set; }

    /// <summary>
    /// Delivery status of the message
    /// </summary>
    [Column("status")]
    public MessageStatus Status { get; set; } = MessageStatus.Sent;

    /// <summary>
    /// Who sent the outgoing message (for manual mode)
    /// </summary>
    [Column("sent_by_user_id")]
    public int? SentByUserId { get; set; }

    /// <summary>
    /// Whether the message was sent by AI
    /// </summary>
    [Column("sent_by_ai")]
    public bool SentByAi { get; set; }

    /// <summary>
    /// When the message was created in our system
    /// </summary>
    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// When the message was delivered (from WhatsApp status)
    /// </summary>
    [Column("delivered_at")]
    public DateTime? DeliveredAt { get; set; }

    /// <summary>
    /// When the message was read (from WhatsApp status)
    /// </summary>
    [Column("read_at")]
    public DateTime? ReadAt { get; set; }

    /// <summary>
    /// Error message if sending failed
    /// </summary>
    [MaxLength(500)]
    [Column("error_message")]
    public string? ErrorMessage { get; set; }
}

public enum MessageDirection
{
    /// <summary>
    /// Message received from customer
    /// </summary>
    Inbound = 0,

    /// <summary>
    /// Message sent to customer
    /// </summary>
    Outbound = 1
}

public enum WhatsAppMessageType
{
    Text = 0,
    Image = 1,
    Audio = 2,
    Video = 3,
    Document = 4,
    Location = 5,
    InteractiveButtonReply = 6,
    InteractiveListReply = 7,
    Template = 8,
    Interactive = 9,
    Unknown = 99
}

public enum MessageStatus
{
    /// <summary>
    /// Message queued for sending
    /// </summary>
    Pending = 0,

    /// <summary>
    /// Message sent to WhatsApp
    /// </summary>
    Sent = 1,

    /// <summary>
    /// Message delivered to user's device
    /// </summary>
    Delivered = 2,

    /// <summary>
    /// Message read by user
    /// </summary>
    Read = 3,

    /// <summary>
    /// Message failed to send
    /// </summary>
    Failed = 4
}

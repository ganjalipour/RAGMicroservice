using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace VatanAI.Integration.WhatsApp.Entities;

/// <summary>
/// Represents a WhatsApp conversation with a customer
/// </summary>
[Table("whatsapp_conversations")]
public class WhatsAppConversation
{
    [Key]
    [Column("id")]
    public int Id { get; set; }

    /// <summary>
    /// The business this conversation belongs to
    /// </summary>
    [Column("business_id")]
    public int BusinessId { get; set; }

    /// <summary>
    /// Customer's WhatsApp phone number (E.164 format)
    /// </summary>
    [Required]
    [MaxLength(20)]
    [Column("customer_phone")]
    public string CustomerPhone { get; set; } = string.Empty;

    /// <summary>
    /// Customer's display name (from WhatsApp profile)
    /// </summary>
    [MaxLength(255)]
    [Column("customer_name")]
    public string? CustomerName { get; set; }

    /// <summary>
    /// Current status of the conversation
    /// </summary>
    [Column("status")]
    public ConversationStatus Status { get; set; } = ConversationStatus.Active;

    /// <summary>
    /// Whether AI is handling this conversation (false = manual mode)
    /// </summary>
    [Column("ai_enabled")]
    public bool AiEnabled { get; set; } = true;

    /// <summary>
    /// Whether this conversation was handed off from AI to human
    /// </summary>
    [Column("is_handoff")]
    public bool IsHandoff { get; set; }

    /// <summary>
    /// User ID of the staff member assigned to this conversation (manual mode)
    /// </summary>
    [Column("assigned_user_id")]
    public int? AssignedUserId { get; set; }

    /// <summary>
    /// When the conversation was created
    /// </summary>
    [Column("created_at")]
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// When the last message was received
    /// </summary>
    [Column("last_message_at")]
    public DateTime LastMessageAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// When the conversation was resolved (if applicable)
    /// </summary>
    [Column("resolved_at")]
    public DateTime? ResolvedAt { get; set; }

    /// <summary>
    /// Count of unread messages from customer
    /// </summary>
    [Column("unread_count")]
    public int UnreadCount { get; set; }

    /// <summary>
    /// Navigation property to messages
    /// </summary>
    public ICollection<WhatsAppMessage> Messages { get; set; } = new List<WhatsAppMessage>();
}

public enum ConversationStatus
{
    /// <summary>
    /// Conversation is active and ongoing
    /// </summary>
    Active = 0,

    /// <summary>
    /// Waiting for business response (manual mode)
    /// </summary>
    Pending = 1,

    /// <summary>
    /// Conversation has been resolved
    /// </summary>
    Resolved = 2,

    /// <summary>
    /// Conversation was archived
    /// </summary>
    Archived = 3
}

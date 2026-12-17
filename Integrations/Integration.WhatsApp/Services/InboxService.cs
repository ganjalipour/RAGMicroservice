using Microsoft.EntityFrameworkCore;
using VatanAI.Integration.WhatsApp.Data;
using VatanAI.Integration.WhatsApp.Entities;
using VatanAI.Integration.WhatsApp.Models;

namespace VatanAI.Integration.WhatsApp.Services;

/// <summary>
/// Service for managing WhatsApp inbox (manual mode conversations)
/// </summary>
public interface IInboxService
{
    /// <summary>
    /// Save an incoming message to the inbox
    /// </summary>
    Task<WhatsAppMessage> SaveIncomingMessageAsync(
        int businessId,
        ParsedWhatsAppMessage message,
        CancellationToken ct = default);

    /// <summary>
    /// Save an outgoing message to the inbox
    /// </summary>
    Task<WhatsAppMessage> SaveOutgoingMessageAsync(
        int conversationId,
        string content,
        int? sentByUserId,
        bool sentByAi,
        string? whatsAppMessageId,
        CancellationToken ct = default);

    /// <summary>
    /// Get or create a conversation for a customer
    /// </summary>
    Task<WhatsAppConversation> CreateOrUpdateConversationAsync(
        int businessId,
        string customerPhone,
        string? customerName,
        bool isHandoff = false,
        CancellationToken ct = default);

    /// <summary>
    /// Get conversations for a business
    /// </summary>
    Task<List<ConversationDto>> GetConversationsAsync(
        int businessId,
        ConversationStatus? status = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default);

    /// <summary>
    /// Get messages for a conversation
    /// </summary>
    Task<List<MessageDto>> GetMessagesAsync(
        int conversationId,
        int page = 1,
        int pageSize = 50,
        CancellationToken ct = default);

    /// <summary>
    /// Get a single conversation
    /// </summary>
    Task<ConversationDto?> GetConversationAsync(int conversationId, CancellationToken ct = default);

    /// <summary>
    /// Send a reply from the business to a conversation
    /// </summary>
    Task<WhatsAppMessage?> SendReplyAsync(
        int conversationId,
        string text,
        int userId,
        CancellationToken ct = default);

    /// <summary>
    /// Mark a conversation as resolved
    /// </summary>
    Task<bool> ResolveConversationAsync(int conversationId, CancellationToken ct = default);

    /// <summary>
    /// Assign a conversation to a staff member
    /// </summary>
    Task<bool> AssignConversationAsync(int conversationId, int userId, CancellationToken ct = default);

    /// <summary>
    /// Get unread count for a business
    /// </summary>
    Task<int> GetUnreadCountAsync(int businessId, CancellationToken ct = default);

    /// <summary>
    /// Mark messages as read
    /// </summary>
    Task MarkConversationAsReadAsync(int conversationId, CancellationToken ct = default);

    /// <summary>
    /// Update message status based on WhatsApp webhook
    /// </summary>
    Task UpdateMessageStatusAsync(string whatsAppMessageId, string status, CancellationToken ct = default);
}

public class InboxService : IInboxService
{
    private readonly WhatsAppDbContext _db;
    private readonly IWhatsAppApiClient _apiClient;
    private readonly IWhatsAppConfigService _configService;
    private readonly ILogger<InboxService> _logger;

    public InboxService(
        WhatsAppDbContext db,
        IWhatsAppApiClient apiClient,
        IWhatsAppConfigService configService,
        ILogger<InboxService> logger)
    {
        _db = db;
        _apiClient = apiClient;
        _configService = configService;
        _logger = logger;
    }

    public async Task<WhatsAppMessage> SaveIncomingMessageAsync(
        int businessId,
        ParsedWhatsAppMessage message,
        CancellationToken ct = default)
    {
        // Get or create conversation
        var conversation = await CreateOrUpdateConversationAsync(
            businessId,
            message.From,
            message.CustomerName,
            ct: ct);

        // Create message entity
        var dbMessage = new WhatsAppMessage
        {
            ConversationId = conversation.Id,
            Direction = MessageDirection.Inbound,
            WhatsAppMessageId = message.MessageId,
            MessageType = MapMessageType(message.Type),
            Content = message.TextContent,
            MediaId = message.MediaId,
            MediaMimeType = message.MediaMimeType,
            Caption = message.Caption,
            InteractiveId = message.InteractiveId,
            InteractiveTitle = message.InteractiveTitle,
            Status = Entities.MessageStatus.Delivered,
            CreatedAt = message.Timestamp
        };

        _db.Messages.Add(dbMessage);

        // Update conversation
        conversation.LastMessageAt = message.Timestamp;
        conversation.UnreadCount++;

        if (conversation.Status == ConversationStatus.Resolved)
        {
            conversation.Status = ConversationStatus.Active;
            conversation.ResolvedAt = null;
        }

        await _db.SaveChangesAsync(ct);

        _logger.LogDebug("Saved incoming message {MessageId} to conversation {ConversationId}",
            message.MessageId, conversation.Id);

        return dbMessage;
    }

    public async Task<WhatsAppMessage> SaveOutgoingMessageAsync(
        int conversationId,
        string content,
        int? sentByUserId,
        bool sentByAi,
        string? whatsAppMessageId,
        CancellationToken ct = default)
    {
        var message = new WhatsAppMessage
        {
            ConversationId = conversationId,
            Direction = MessageDirection.Outbound,
            WhatsAppMessageId = whatsAppMessageId,
            MessageType = Entities.WhatsAppMessageType.Text,
            Content = content,
            SentByUserId = sentByUserId,
            SentByAi = sentByAi,
            Status = whatsAppMessageId != null ? Entities.MessageStatus.Sent : Entities.MessageStatus.Failed,
            CreatedAt = DateTime.UtcNow
        };

        _db.Messages.Add(message);

        // Update conversation timestamp
        var conversation = await _db.Conversations.FindAsync([conversationId], ct);
        if (conversation != null)
        {
            conversation.LastMessageAt = DateTime.UtcNow;
        }

        await _db.SaveChangesAsync(ct);

        return message;
    }

    public async Task<WhatsAppConversation> CreateOrUpdateConversationAsync(
        int businessId,
        string customerPhone,
        string? customerName,
        bool isHandoff = false,
        CancellationToken ct = default)
    {
        var conversation = await _db.Conversations
            .FirstOrDefaultAsync(c => c.BusinessId == businessId && c.CustomerPhone == customerPhone, ct);

        if (conversation == null)
        {
            conversation = new WhatsAppConversation
            {
                BusinessId = businessId,
                CustomerPhone = customerPhone,
                CustomerName = customerName,
                IsHandoff = isHandoff,
                AiEnabled = !isHandoff, // If handoff, disable AI
                Status = isHandoff ? ConversationStatus.Pending : ConversationStatus.Active,
                CreatedAt = DateTime.UtcNow,
                LastMessageAt = DateTime.UtcNow
            };

            _db.Conversations.Add(conversation);
            await _db.SaveChangesAsync(ct);

            _logger.LogInformation("Created new conversation {ConversationId} for {CustomerPhone}",
                conversation.Id, customerPhone);
        }
        else
        {
            // Update existing conversation
            if (!string.IsNullOrEmpty(customerName) && conversation.CustomerName != customerName)
            {
                conversation.CustomerName = customerName;
            }

            if (isHandoff && !conversation.IsHandoff)
            {
                conversation.IsHandoff = true;
                conversation.AiEnabled = false;
                conversation.Status = ConversationStatus.Pending;
            }

            await _db.SaveChangesAsync(ct);
        }

        return conversation;
    }

    public async Task<List<ConversationDto>> GetConversationsAsync(
        int businessId,
        ConversationStatus? status = null,
        int page = 1,
        int pageSize = 20,
        CancellationToken ct = default)
    {
        var query = _db.Conversations
            .Where(c => c.BusinessId == businessId);

        if (status.HasValue)
        {
            query = query.Where(c => c.Status == status.Value);
        }

        var conversations = await query
            .OrderByDescending(c => c.LastMessageAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(c => new ConversationDto
            {
                Id = c.Id,
                CustomerPhone = c.CustomerPhone,
                CustomerName = c.CustomerName,
                Status = c.Status.ToString(),
                AiEnabled = c.AiEnabled,
                IsHandoff = c.IsHandoff,
                AssignedUserId = c.AssignedUserId,
                UnreadCount = c.UnreadCount,
                LastMessageAt = c.LastMessageAt,
                CreatedAt = c.CreatedAt
            })
            .ToListAsync(ct);

        return conversations;
    }

    public async Task<List<MessageDto>> GetMessagesAsync(
        int conversationId,
        int page = 1,
        int pageSize = 50,
        CancellationToken ct = default)
    {
        var messages = await _db.Messages
            .Where(m => m.ConversationId == conversationId)
            .OrderByDescending(m => m.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(m => new MessageDto
            {
                Id = m.Id,
                Direction = m.Direction.ToString(),
                MessageType = m.MessageType.ToString(),
                Content = m.Content,
                MediaUrl = m.MediaUrl,
                Caption = m.Caption,
                InteractiveId = m.InteractiveId,
                InteractiveTitle = m.InteractiveTitle,
                Status = m.Status.ToString(),
                SentByUserId = m.SentByUserId,
                SentByAi = m.SentByAi,
                CreatedAt = m.CreatedAt,
                DeliveredAt = m.DeliveredAt,
                ReadAt = m.ReadAt
            })
            .ToListAsync(ct);

        // Return in chronological order
        messages.Reverse();
        return messages;
    }

    public async Task<ConversationDto?> GetConversationAsync(int conversationId, CancellationToken ct = default)
    {
        return await _db.Conversations
            .Where(c => c.Id == conversationId)
            .Select(c => new ConversationDto
            {
                Id = c.Id,
                BusinessId = c.BusinessId,
                CustomerPhone = c.CustomerPhone,
                CustomerName = c.CustomerName,
                Status = c.Status.ToString(),
                AiEnabled = c.AiEnabled,
                IsHandoff = c.IsHandoff,
                AssignedUserId = c.AssignedUserId,
                UnreadCount = c.UnreadCount,
                LastMessageAt = c.LastMessageAt,
                CreatedAt = c.CreatedAt,
                ResolvedAt = c.ResolvedAt
            })
            .FirstOrDefaultAsync(ct);
    }

    public async Task<WhatsAppMessage?> SendReplyAsync(
        int conversationId,
        string text,
        int userId,
        CancellationToken ct = default)
    {
        var conversation = await _db.Conversations.FindAsync([conversationId], ct);
        if (conversation == null)
        {
            _logger.LogWarning("Conversation {ConversationId} not found", conversationId);
            return null;
        }

        // Get config for this business
        var config = await _configService.GetConfigAsync(conversation.BusinessId, ct);
        if (config == null)
        {
            _logger.LogWarning("No WhatsApp config for business {BusinessId}", conversation.BusinessId);
            return null;
        }

        // Send message via WhatsApp API
        var response = await _apiClient.SendTextMessageAsync(
            config.PhoneNumberId,
            config.AccessToken,
            conversation.CustomerPhone,
            text,
            ct: ct);

        var whatsAppMessageId = response?.Messages?.FirstOrDefault()?.Id;

        // Save message to database
        var message = await SaveOutgoingMessageAsync(
            conversationId,
            text,
            userId,
            sentByAi: false,
            whatsAppMessageId,
            ct);

        // Update conversation status
        conversation.Status = ConversationStatus.Active;
        conversation.LastMessageAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        _logger.LogInformation("Sent reply to conversation {ConversationId} by user {UserId}",
            conversationId, userId);

        return message;
    }

    public async Task<bool> ResolveConversationAsync(int conversationId, CancellationToken ct = default)
    {
        var conversation = await _db.Conversations.FindAsync([conversationId], ct);
        if (conversation == null)
        {
            return false;
        }

        conversation.Status = ConversationStatus.Resolved;
        conversation.ResolvedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);

        _logger.LogInformation("Resolved conversation {ConversationId}", conversationId);
        return true;
    }

    public async Task<bool> AssignConversationAsync(int conversationId, int userId, CancellationToken ct = default)
    {
        var conversation = await _db.Conversations.FindAsync([conversationId], ct);
        if (conversation == null)
        {
            return false;
        }

        conversation.AssignedUserId = userId;
        await _db.SaveChangesAsync(ct);

        _logger.LogInformation("Assigned conversation {ConversationId} to user {UserId}",
            conversationId, userId);
        return true;
    }

    public async Task<int> GetUnreadCountAsync(int businessId, CancellationToken ct = default)
    {
        return await _db.Conversations
            .Where(c => c.BusinessId == businessId && c.UnreadCount > 0)
            .SumAsync(c => c.UnreadCount, ct);
    }

    public async Task MarkConversationAsReadAsync(int conversationId, CancellationToken ct = default)
    {
        var conversation = await _db.Conversations.FindAsync([conversationId], ct);
        if (conversation != null)
        {
            conversation.UnreadCount = 0;
            await _db.SaveChangesAsync(ct);
        }
    }

    public async Task UpdateMessageStatusAsync(string whatsAppMessageId, string status, CancellationToken ct = default)
    {
        var message = await _db.Messages
            .FirstOrDefaultAsync(m => m.WhatsAppMessageId == whatsAppMessageId, ct);

        if (message == null)
        {
            _logger.LogDebug("Message {MessageId} not found for status update", whatsAppMessageId);
            return;
        }

        switch (status.ToLowerInvariant())
        {
            case "delivered":
                message.Status = Entities.MessageStatus.Delivered;
                message.DeliveredAt = DateTime.UtcNow;
                break;
            case "read":
                message.Status = Entities.MessageStatus.Read;
                message.ReadAt = DateTime.UtcNow;
                break;
            case "failed":
                message.Status = Entities.MessageStatus.Failed;
                break;
        }

        await _db.SaveChangesAsync(ct);
    }

    private static Entities.WhatsAppMessageType MapMessageType(Models.WhatsAppMessageType type)
    {
        return type switch
        {
            Models.WhatsAppMessageType.Text => Entities.WhatsAppMessageType.Text,
            Models.WhatsAppMessageType.Image => Entities.WhatsAppMessageType.Image,
            Models.WhatsAppMessageType.Audio => Entities.WhatsAppMessageType.Audio,
            Models.WhatsAppMessageType.Video => Entities.WhatsAppMessageType.Video,
            Models.WhatsAppMessageType.Document => Entities.WhatsAppMessageType.Document,
            Models.WhatsAppMessageType.Location => Entities.WhatsAppMessageType.Location,
            Models.WhatsAppMessageType.InteractiveButtonReply => Entities.WhatsAppMessageType.InteractiveButtonReply,
            Models.WhatsAppMessageType.InteractiveListReply => Entities.WhatsAppMessageType.InteractiveListReply,
            _ => Entities.WhatsAppMessageType.Unknown
        };
    }
}

#region DTOs

public class ConversationDto
{
    public int Id { get; set; }
    public int BusinessId { get; set; }
    public string CustomerPhone { get; set; } = string.Empty;
    public string? CustomerName { get; set; }
    public string Status { get; set; } = string.Empty;
    public bool AiEnabled { get; set; }
    public bool IsHandoff { get; set; }
    public int? AssignedUserId { get; set; }
    public int UnreadCount { get; set; }
    public DateTime LastMessageAt { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? ResolvedAt { get; set; }
}

public class MessageDto
{
    public int Id { get; set; }
    public string Direction { get; set; } = string.Empty;
    public string MessageType { get; set; } = string.Empty;
    public string? Content { get; set; }
    public string? MediaUrl { get; set; }
    public string? Caption { get; set; }
    public string? InteractiveId { get; set; }
    public string? InteractiveTitle { get; set; }
    public string Status { get; set; } = string.Empty;
    public int? SentByUserId { get; set; }
    public bool SentByAi { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime? DeliveredAt { get; set; }
    public DateTime? ReadAt { get; set; }
}

#endregion

using Microsoft.AspNetCore.Mvc;
using VatanAI.Integration.WhatsApp.Entities;
using VatanAI.Integration.WhatsApp.Services;

namespace VatanAI.Integration.WhatsApp.Controllers;

/// <summary>
/// API controller for managing WhatsApp inbox (manual mode)
/// </summary>
[ApiController]
[Route("whatsapp/inbox")]
public class InboxController : ControllerBase
{
    private readonly IInboxService _inboxService;
    private readonly ILogger<InboxController> _logger;

    public InboxController(IInboxService inboxService, ILogger<InboxController> logger)
    {
        _inboxService = inboxService;
        _logger = logger;
    }

    /// <summary>
    /// Get conversations for a business
    /// </summary>
    [HttpGet("conversations")]
    public async Task<ActionResult<ConversationsResponse>> GetConversations(
        [FromQuery] int businessId,
        [FromQuery] string? status = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20,
        CancellationToken ct = default)
    {
        if (businessId <= 0)
        {
            return BadRequest("Invalid business ID");
        }

        ConversationStatus? statusFilter = null;
        if (!string.IsNullOrEmpty(status) && Enum.TryParse<ConversationStatus>(status, true, out var parsedStatus))
        {
            statusFilter = parsedStatus;
        }

        var conversations = await _inboxService.GetConversationsAsync(businessId, statusFilter, page, pageSize, ct);

        return Ok(new ConversationsResponse
        {
            Conversations = conversations,
            Page = page,
            PageSize = pageSize,
            HasMore = conversations.Count == pageSize
        });
    }

    /// <summary>
    /// Get a single conversation
    /// </summary>
    [HttpGet("conversations/{conversationId:int}")]
    public async Task<ActionResult<ConversationDto>> GetConversation(
        int conversationId,
        CancellationToken ct = default)
    {
        var conversation = await _inboxService.GetConversationAsync(conversationId, ct);

        if (conversation == null)
        {
            return NotFound();
        }

        return Ok(conversation);
    }

    /// <summary>
    /// Get messages for a conversation
    /// </summary>
    [HttpGet("conversations/{conversationId:int}/messages")]
    public async Task<ActionResult<MessagesResponse>> GetMessages(
        int conversationId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50,
        CancellationToken ct = default)
    {
        // Mark as read when messages are fetched
        await _inboxService.MarkConversationAsReadAsync(conversationId, ct);

        var messages = await _inboxService.GetMessagesAsync(conversationId, page, pageSize, ct);

        return Ok(new MessagesResponse
        {
            Messages = messages,
            Page = page,
            PageSize = pageSize,
            HasMore = messages.Count == pageSize
        });
    }

    /// <summary>
    /// Send a reply to a conversation
    /// </summary>
    [HttpPost("conversations/{conversationId:int}/reply")]
    public async Task<ActionResult<ReplyResponse>> SendReply(
        int conversationId,
        [FromBody] SendReplyRequest request,
        CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Text))
        {
            return BadRequest("Text is required");
        }

        if (request.UserId <= 0)
        {
            return BadRequest("Valid user ID is required");
        }

        var message = await _inboxService.SendReplyAsync(conversationId, request.Text, request.UserId, ct);

        if (message == null)
        {
            return NotFound("Conversation not found or failed to send message");
        }

        return Ok(new ReplyResponse
        {
            Success = true,
            MessageId = message.Id,
            WhatsAppMessageId = message.WhatsAppMessageId
        });
    }

    /// <summary>
    /// Resolve a conversation
    /// </summary>
    [HttpPost("conversations/{conversationId:int}/resolve")]
    public async Task<ActionResult> ResolveConversation(
        int conversationId,
        CancellationToken ct = default)
    {
        var success = await _inboxService.ResolveConversationAsync(conversationId, ct);

        if (!success)
        {
            return NotFound();
        }

        return Ok(new { success = true });
    }

    /// <summary>
    /// Assign a conversation to a staff member
    /// </summary>
    [HttpPost("conversations/{conversationId:int}/assign")]
    public async Task<ActionResult> AssignConversation(
        int conversationId,
        [FromBody] AssignRequest request,
        CancellationToken ct = default)
    {
        if (request.UserId <= 0)
        {
            return BadRequest("Valid user ID is required");
        }

        var success = await _inboxService.AssignConversationAsync(conversationId, request.UserId, ct);

        if (!success)
        {
            return NotFound();
        }

        return Ok(new { success = true });
    }

    /// <summary>
    /// Get unread message count for a business
    /// </summary>
    [HttpGet("unread-count")]
    public async Task<ActionResult<UnreadCountResponse>> GetUnreadCount(
        [FromQuery] int businessId,
        CancellationToken ct = default)
    {
        if (businessId <= 0)
        {
            return BadRequest("Invalid business ID");
        }

        var count = await _inboxService.GetUnreadCountAsync(businessId, ct);

        return Ok(new UnreadCountResponse { Count = count });
    }
}

#region Request/Response Models

public class ConversationsResponse
{
    public List<ConversationDto> Conversations { get; set; } = [];
    public int Page { get; set; }
    public int PageSize { get; set; }
    public bool HasMore { get; set; }
}

public class MessagesResponse
{
    public List<MessageDto> Messages { get; set; } = [];
    public int Page { get; set; }
    public int PageSize { get; set; }
    public bool HasMore { get; set; }
}

public class SendReplyRequest
{
    public string Text { get; set; } = string.Empty;
    public int UserId { get; set; }
}

public class AssignRequest
{
    public int UserId { get; set; }
}

public class ReplyResponse
{
    public bool Success { get; set; }
    public int MessageId { get; set; }
    public string? WhatsAppMessageId { get; set; }
}

public class UnreadCountResponse
{
    public int Count { get; set; }
}

#endregion

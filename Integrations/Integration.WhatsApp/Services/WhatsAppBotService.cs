using VatanAI.Integration.WhatsApp.Models;
using VatanAI.Shared.Grpc.Core;
using VatanAI.Shared.Grpc.Integrations.AI;

namespace VatanAI.Integration.WhatsApp.Services;

/// <summary>
/// Orchestrates WhatsApp message processing by coordinating between
/// WhatsApp API, AI service, chat history, and business configuration.
/// </summary>
public interface IWhatsAppBotService
{
    /// <summary>
    /// Process an incoming WhatsApp message
    /// </summary>
    Task ProcessMessageAsync(int businessId, WhatsAppBusinessConfig config, ParsedWhatsAppMessage message, CancellationToken ct = default);

    /// <summary>
    /// Process a message status update (delivered, read, etc.)
    /// </summary>
    Task ProcessStatusUpdateAsync(int businessId, MessageStatus status, CancellationToken ct = default);

    /// <summary>
    /// Send a text message to a WhatsApp user
    /// </summary>
    Task<bool> SendTextMessageAsync(int businessId, string to, string text, string? replyToMessageId = null, CancellationToken ct = default);

    /// <summary>
    /// Send an interactive message (buttons or list)
    /// </summary>
    Task<bool> SendInteractiveMessageAsync(int businessId, string to, InteractiveMessage interactive, CancellationToken ct = default);
}

public class WhatsAppBotService : IWhatsAppBotService
{
    private readonly IWhatsAppApiClient _apiClient;
    private readonly IWhatsAppConfigService _configService;
    private readonly IInteractiveMessageService _interactiveService;
    private readonly IInboxService _inboxService;
    private readonly ISessionTrackingService _sessionTrackingService;
    private readonly AIService.AIServiceClient _aiClient;
    private readonly ChatHistory.ChatHistoryClient _chatHistoryClient;
    private readonly CustomerService.CustomerServiceClient _customerClient;
    private readonly ILogger<WhatsAppBotService> _logger;

    public WhatsAppBotService(
        IWhatsAppApiClient apiClient,
        IWhatsAppConfigService configService,
        IInteractiveMessageService interactiveService,
        IInboxService inboxService,
        ISessionTrackingService sessionTrackingService,
        AIService.AIServiceClient aiClient,
        ChatHistory.ChatHistoryClient chatHistoryClient,
        CustomerService.CustomerServiceClient customerClient,
        ILogger<WhatsAppBotService> logger)
    {
        _apiClient = apiClient;
        _configService = configService;
        _interactiveService = interactiveService;
        _inboxService = inboxService;
        _sessionTrackingService = sessionTrackingService;
        _aiClient = aiClient;
        _chatHistoryClient = chatHistoryClient;
        _customerClient = customerClient;
        _logger = logger;
    }

    public async Task ProcessMessageAsync(
        int businessId,
        WhatsAppBusinessConfig config,
        ParsedWhatsAppMessage message,
        CancellationToken ct = default)
    {
        _logger.LogInformation(
            "Processing WhatsApp message from {From} for business {BusinessId}: Type={Type}",
            message.From, businessId, message.Type);

        try
        {
            // Mark message as read
            _ = _apiClient.MarkMessageAsReadAsync(
                config.PhoneNumberId,
                config.AccessToken,
                message.MessageId,
                ct);

            // Track session for lead capture
            await _sessionTrackingService.UpdateActivityAsync(
                businessId,
                message.From,
                message.CustomerName,
                "whatsapp");

            if (config.AiEnabled)
            {
                await ProcessWithAIAsync(businessId, config, message, ct);
            }
            else
            {
                await ProcessManualModeAsync(businessId, config, message, ct);
            }
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error processing message {MessageId} for business {BusinessId}",
                message.MessageId, businessId);

            // Send error message to user
            await _apiClient.SendTextMessageAsync(
                config.PhoneNumberId,
                config.AccessToken,
                message.From,
                "Sorry, I'm having trouble processing your message. Please try again later.",
                ct: ct);
        }
    }

    public async Task ProcessStatusUpdateAsync(int businessId, MessageStatus status, CancellationToken ct = default)
    {
        _logger.LogDebug(
            "Message status update for business {BusinessId}: {MessageId} -> {Status}",
            businessId, status.Id, status.Status);

        // Update message status in inbox if tracking
        await _inboxService.UpdateMessageStatusAsync(status.Id, status.Status, ct);
    }

    public async Task<bool> SendTextMessageAsync(
        int businessId,
        string to,
        string text,
        string? replyToMessageId = null,
        CancellationToken ct = default)
    {
        var config = await _configService.GetConfigAsync(businessId, ct);
        if (config == null)
        {
            _logger.LogWarning("No config for business {BusinessId}", businessId);
            return false;
        }

        var response = await _apiClient.SendTextMessageAsync(
            config.PhoneNumberId,
            config.AccessToken,
            to,
            text,
            replyToMessageId,
            ct);

        return response != null;
    }

    public async Task<bool> SendInteractiveMessageAsync(
        int businessId,
        string to,
        InteractiveMessage interactive,
        CancellationToken ct = default)
    {
        var config = await _configService.GetConfigAsync(businessId, ct);
        if (config == null)
        {
            _logger.LogWarning("No config for business {BusinessId}", businessId);
            return false;
        }

        if (interactive.Type == "button")
        {
            var buttons = interactive.Action.Buttons?
                .Select(b => (b.Reply.Id, b.Reply.Title))
                .ToList() ?? [];

            var response = await _apiClient.SendInteractiveButtonsAsync(
                config.PhoneNumberId,
                config.AccessToken,
                to,
                interactive.Body.Text,
                buttons,
                interactive.Header?.Text,
                interactive.Footer?.Text,
                ct);

            return response != null;
        }
        else if (interactive.Type == "list")
        {
            var response = await _apiClient.SendInteractiveListAsync(
                config.PhoneNumberId,
                config.AccessToken,
                to,
                interactive.Body.Text,
                interactive.Action.Button ?? "Options",
                interactive.Action.Sections ?? [],
                interactive.Header?.Text,
                interactive.Footer?.Text,
                ct);

            return response != null;
        }

        return false;
    }

    #region AI Processing

    private async Task ProcessWithAIAsync(
        int businessId,
        WhatsAppBusinessConfig config,
        ParsedWhatsAppMessage message,
        CancellationToken ct)
    {
        // Handle interactive replies specially
        if (message.Type is WhatsAppMessageType.InteractiveButtonReply or WhatsAppMessageType.InteractiveListReply)
        {
            await HandleInteractiveReplyAsync(businessId, config, message, ct);
            return;
        }

        // Handle media messages
        if (message.Type is WhatsAppMessageType.Audio or WhatsAppMessageType.Image or WhatsAppMessageType.Video or WhatsAppMessageType.Document)
        {
            await HandleMediaMessageAsync(businessId, config, message, ct);
            return;
        }

        // Handle text messages
        if (message.Type == WhatsAppMessageType.Text && !string.IsNullOrEmpty(message.TextContent))
        {
            await HandleTextMessageWithAIAsync(businessId, config, message, ct);
            return;
        }

        // Handle location messages
        if (message.Type == WhatsAppMessageType.Location)
        {
            await HandleLocationMessageAsync(businessId, config, message, ct);
            return;
        }

        _logger.LogWarning("Unsupported message type: {Type}", message.Type);
        await _apiClient.SendTextMessageAsync(
            config.PhoneNumberId,
            config.AccessToken,
            message.From,
            "Sorry, I don't understand this type of message yet.",
            ct: ct);
    }

    private async Task HandleTextMessageWithAIAsync(
        int businessId,
        WhatsAppBusinessConfig config,
        ParsedWhatsAppMessage message,
        CancellationToken ct)
    {
        var userId = message.From;
        var textContent = message.TextContent!;

        // Get conversation history
        var historyResponse = await _chatHistoryClient.GetHistoryByTokensAsync(
            new GetHistoryByTokensRequest
            {
                BusinessId = businessId.ToString(),
                ExternalUserId = userId,
                Channel = "whatsapp",
                MaxTokens = 4000,
                ReserveTokens = 1000
            },
            cancellationToken: ct);

        // Save user message
        var messageTokens = EstimateTokens(textContent);
        await _chatHistoryClient.SaveMessageAsync(new SaveMessageRequest
        {
            BusinessId = businessId.ToString(),
            ExternalUserId = userId,
            Channel = "whatsapp",
            ChatId = userId,
            Role = "user",
            Content = textContent,
            ExternalMessageId = message.MessageId,
            TokenCount = messageTokens
        }, cancellationToken: ct);

        // Build AI request
        var aiRequest = new AIPrompt
        {
            BusinessId = businessId.ToString(),
            ConversationId = userId.GetHashCode(), // Use phone hash as conversation ID
            Content = textContent,
            UserId = userId,
            Channel = "whatsapp",
            MessageId = message.MessageId,
            Constraints = new AIPromptConstraints { Temperature = 0.7f, MaxTokens = 1024 }
        };

        // Add WhatsApp metadata
        AddWhatsAppMetadata(aiRequest, message);

        // Add conversation history
        foreach (var historyMessage in historyResponse.Messages)
        {
            aiRequest.History.Add(new ConversationMessage
            {
                Role = historyMessage.Role,
                Content = historyMessage.Content
            });
        }

        // Call AI service
        var aiResponse = await _aiClient.SendMessageAsync(aiRequest, cancellationToken: ct);

        if (aiResponse.Success && !string.IsNullOrEmpty(aiResponse.ResponseText))
        {
            // Check if AI response indicates specific actions
            var responseAction = ParseAIResponseForActions(aiResponse.ResponseText);

            if (responseAction.HasInteractiveContent)
            {
                await SendAIResponseWithInteractiveAsync(businessId, config, message.From, aiResponse.ResponseText, responseAction, ct);
            }
            else
            {
                await _apiClient.SendTextMessageAsync(
                    config.PhoneNumberId,
                    config.AccessToken,
                    message.From,
                    aiResponse.ResponseText,
                    ct: ct);
            }

            // Save assistant response (fire and forget)
            var responseTokens = EstimateTokens(aiResponse.ResponseText);
            _ = _chatHistoryClient.SaveMessageAsync(new SaveMessageRequest
            {
                BusinessId = businessId.ToString(),
                ExternalUserId = userId,
                Channel = "whatsapp",
                ChatId = userId,
                Role = "assistant",
                Content = aiResponse.ResponseText,
                TokenCount = responseTokens
            }, cancellationToken: ct);
        }
        else
        {
            var errorMessage = aiResponse.UserFriendlyMessage ?? aiResponse.ErrorMessage ?? "I'm having trouble right now. Please try again.";
            _logger.LogWarning("AI error: [{Code}] {Message}", aiResponse.ErrorCode, aiResponse.ErrorMessage);

            await _apiClient.SendTextMessageAsync(
                config.PhoneNumberId,
                config.AccessToken,
                message.From,
                errorMessage,
                ct: ct);
        }
    }

    private async Task HandleInteractiveReplyAsync(
        int businessId,
        WhatsAppBusinessConfig config,
        ParsedWhatsAppMessage message,
        CancellationToken ct)
    {
        var actionId = message.InteractiveId;
        var actionTitle = message.InteractiveTitle;

        _logger.LogInformation("Interactive reply: {Id} - {Title}", actionId, actionTitle);

        // Parse action ID to determine what to do
        // Format: action_type:param1:param2
        var parts = actionId?.Split(':') ?? [];
        var actionType = parts.Length > 0 ? parts[0] : string.Empty;

        switch (actionType.ToLowerInvariant())
        {
            case "menu":
                await HandleMenuActionAsync(businessId, config, message, parts, ct);
                break;

            case "service":
                await HandleServiceActionAsync(businessId, config, message, parts, ct);
                break;

            case "slot":
                await HandleSlotActionAsync(businessId, config, message, parts, ct);
                break;

            case "confirm":
                await HandleConfirmActionAsync(businessId, config, message, parts, ct);
                break;

            case "cancel":
                await HandleCancelActionAsync(businessId, config, message, parts, ct);
                break;

            case "human":
                await HandleHumanHandoffAsync(businessId, config, message, ct);
                break;

            default:
                // Treat as free text and send to AI
                var textContent = actionTitle ?? actionId ?? "Selected option";
                await HandleTextMessageWithAIAsync(
                    businessId,
                    config,
                    message with { Type = WhatsAppMessageType.Text, TextContent = textContent },
                    ct);
                break;
        }
    }

    private async Task HandleMenuActionAsync(
        int businessId,
        WhatsAppBusinessConfig config,
        ParsedWhatsAppMessage message,
        string[] parts,
        CancellationToken ct)
    {
        var menuAction = parts.Length > 1 ? parts[1] : "main";

        switch (menuAction.ToLowerInvariant())
        {
            case "services":
                var servicesMenu = await _interactiveService.BuildServicesListAsync(businessId, ct);
                await SendInteractiveAsync(config, message.From, servicesMenu, ct);
                break;

            case "book":
                var bookingMenu = await _interactiveService.BuildBookingMenuAsync(businessId, ct);
                await SendInteractiveAsync(config, message.From, bookingMenu, ct);
                break;

            case "appointments":
                await ShowUserAppointmentsAsync(businessId, config, message, ct);
                break;

            case "help":
                var helpMenu = await _interactiveService.BuildHelpMenuAsync(businessId, ct);
                await SendInteractiveAsync(config, message.From, helpMenu, ct);
                break;

            default:
                var mainMenu = await _interactiveService.BuildMainMenuAsync(businessId, config.BusinessName, ct);
                await SendInteractiveAsync(config, message.From, mainMenu, ct);
                break;
        }
    }

    private async Task HandleServiceActionAsync(
        int businessId,
        WhatsAppBusinessConfig config,
        ParsedWhatsAppMessage message,
        string[] parts,
        CancellationToken ct)
    {
        if (parts.Length < 2 || !int.TryParse(parts[1], out var serviceId))
        {
            await _apiClient.SendTextMessageAsync(
                config.PhoneNumberId,
                config.AccessToken,
                message.From,
                "Invalid service selection. Please try again.",
                ct: ct);
            return;
        }

        // Show available time slots for the service
        var today = DateTime.UtcNow.Date;
        var timeSlotsMenu = await _interactiveService.BuildTimeSlotsAsync(businessId, serviceId, today, ct);
        await SendInteractiveAsync(config, message.From, timeSlotsMenu, ct);
    }

    private async Task HandleSlotActionAsync(
        int businessId,
        WhatsAppBusinessConfig config,
        ParsedWhatsAppMessage message,
        string[] parts,
        CancellationToken ct)
    {
        // Format: slot:serviceId:datetime
        if (parts.Length < 3)
        {
            await _apiClient.SendTextMessageAsync(
                config.PhoneNumberId,
                config.AccessToken,
                message.From,
                "Invalid time slot selection. Please try again.",
                ct: ct);
            return;
        }

        var serviceId = int.Parse(parts[1]);
        var dateTime = DateTime.Parse(parts[2]);

        // Show confirmation
        var confirmMenu = await _interactiveService.BuildBookingConfirmationAsync(
            businessId,
            serviceId,
            dateTime,
            message.From,
            message.CustomerName,
            ct);

        await SendInteractiveAsync(config, message.From, confirmMenu, ct);
    }

    private async Task HandleConfirmActionAsync(
        int businessId,
        WhatsAppBusinessConfig config,
        ParsedWhatsAppMessage message,
        string[] parts,
        CancellationToken ct)
    {
        // Format: confirm:serviceId:datetime
        if (parts.Length < 3)
        {
            return;
        }

        var serviceId = int.Parse(parts[1]);
        var dateTime = DateTime.Parse(parts[2]);

        // Create booking through AI (which has the booking tools)
        var bookingRequest = $"Book appointment for service ID {serviceId} at {dateTime:yyyy-MM-dd HH:mm}";
        await HandleTextMessageWithAIAsync(
            businessId,
            config,
            message with { Type = WhatsAppMessageType.Text, TextContent = bookingRequest },
            ct);
    }

    private async Task HandleCancelActionAsync(
        int businessId,
        WhatsAppBusinessConfig config,
        ParsedWhatsAppMessage message,
        string[] parts,
        CancellationToken ct)
    {
        // Return to main menu
        var mainMenu = await _interactiveService.BuildMainMenuAsync(businessId, config.BusinessName, ct);
        await SendInteractiveAsync(config, message.From, mainMenu, ct);
    }

    private async Task HandleHumanHandoffAsync(
        int businessId,
        WhatsAppBusinessConfig config,
        ParsedWhatsAppMessage message,
        CancellationToken ct)
    {
        _logger.LogInformation("Human handoff requested for business {BusinessId} from {From}",
            businessId, message.From);

        // Switch conversation to manual mode
        await _inboxService.CreateOrUpdateConversationAsync(
            businessId,
            message.From,
            message.CustomerName,
            isHandoff: true,
            ct);

        await _apiClient.SendTextMessageAsync(
            config.PhoneNumberId,
            config.AccessToken,
            message.From,
            "I'm connecting you with a human agent. Someone will respond to you shortly. Thank you for your patience!",
            ct: ct);

        // TODO: Notify business via MassTransit event
    }

    private async Task HandleMediaMessageAsync(
        int businessId,
        WhatsAppBusinessConfig config,
        ParsedWhatsAppMessage message,
        CancellationToken ct)
    {
        if (string.IsNullOrEmpty(message.MediaId))
        {
            _logger.LogWarning("Media message without media ID");
            return;
        }

        // Get media URL
        var mediaInfo = await _apiClient.GetMediaUrlAsync(config.AccessToken, message.MediaId, ct);
        if (mediaInfo == null)
        {
            await _apiClient.SendTextMessageAsync(
                config.PhoneNumberId,
                config.AccessToken,
                message.From,
                "Sorry, I couldn't process your media. Please try again.",
                ct: ct);
            return;
        }

        // Download media
        var mediaData = await _apiClient.DownloadMediaAsync(config.AccessToken, mediaInfo.Url, ct);
        if (mediaData == null)
        {
            await _apiClient.SendTextMessageAsync(
                config.PhoneNumberId,
                config.AccessToken,
                message.From,
                "Sorry, I couldn't download your media. Please try again.",
                ct: ct);
            return;
        }

        // Process through AI media service
        var mediaType = message.Type switch
        {
            WhatsAppMessageType.Audio => "audio",
            WhatsAppMessageType.Image => "image",
            WhatsAppMessageType.Video => "video",
            WhatsAppMessageType.Document => "document",
            _ => "unknown"
        };

        var purpose = message.Type switch
        {
            WhatsAppMessageType.Audio => AttachmentPurpose.Transcribe,
            WhatsAppMessageType.Image => string.IsNullOrEmpty(message.Caption) ? AttachmentPurpose.Describe : AttachmentPurpose.Analyze,
            WhatsAppMessageType.Document => AttachmentPurpose.ExtractText,
            _ => AttachmentPurpose.Analyze
        };

        var response = await _aiClient.ProcessMediaAsync(new ProcessMediaRequest
        {
            BusinessId = businessId.ToString(),
            UserQuery = message.Caption ?? $"Process this {mediaType}",
            Attachment = new MediaAttachment
            {
                MediaType = mediaType,
                MimeType = message.MediaMimeType ?? "application/octet-stream",
                Data = Google.Protobuf.ByteString.CopyFrom(mediaData),
                Purpose = purpose
            }
        }, cancellationToken: ct);

        if (response.Success)
        {
            var extractedText = response.ExtractedText ?? response.Description;
            if (!string.IsNullOrEmpty(extractedText))
            {
                // Process extracted text through AI
                var contextualPrompt = message.Caption != null
                    ? $"[{mediaType} content: {extractedText}]\n\nUser's question: {message.Caption}"
                    : extractedText;

                await HandleTextMessageWithAIAsync(
                    businessId,
                    config,
                    message with { Type = WhatsAppMessageType.Text, TextContent = contextualPrompt },
                    ct);
            }
            else
            {
                await _apiClient.SendTextMessageAsync(
                    config.PhoneNumberId,
                    config.AccessToken,
                    message.From,
                    "I received your media but couldn't extract any text from it.",
                    ct: ct);
            }
        }
        else
        {
            await _apiClient.SendTextMessageAsync(
                config.PhoneNumberId,
                config.AccessToken,
                message.From,
                $"Sorry, I couldn't process your {mediaType}: {response.ErrorMessage ?? "Unknown error"}",
                ct: ct);
        }
    }

    private async Task HandleLocationMessageAsync(
        int businessId,
        WhatsAppBusinessConfig config,
        ParsedWhatsAppMessage message,
        CancellationToken ct)
    {
        var location = message.Location;
        if (location == null) return;

        var locationText = $"Location shared: {location.Latitude}, {location.Longitude}";
        if (!string.IsNullOrEmpty(location.Name))
            locationText += $" ({location.Name})";
        if (!string.IsNullOrEmpty(location.Address))
            locationText += $" - {location.Address}";

        // Process through AI
        await HandleTextMessageWithAIAsync(
            businessId,
            config,
            message with { Type = WhatsAppMessageType.Text, TextContent = locationText },
            ct);
    }

    private async Task ShowUserAppointmentsAsync(
        int businessId,
        WhatsAppBusinessConfig config,
        ParsedWhatsAppMessage message,
        CancellationToken ct)
    {
        // Ask AI to show appointments
        await HandleTextMessageWithAIAsync(
            businessId,
            config,
            message with { Type = WhatsAppMessageType.Text, TextContent = "Show my appointments" },
            ct);
    }

    #endregion

    #region Manual Mode Processing

    private async Task ProcessManualModeAsync(
        int businessId,
        WhatsAppBusinessConfig config,
        ParsedWhatsAppMessage message,
        CancellationToken ct)
    {
        _logger.LogInformation("Processing message in manual mode for business {BusinessId}", businessId);

        // Save message to inbox
        await _inboxService.SaveIncomingMessageAsync(businessId, message, ct);

        // Send acknowledgment to user (optional - configurable)
        // For now, we'll let the business respond manually without auto-reply
    }

    #endregion

    #region Helpers

    private async Task SendInteractiveAsync(
        WhatsAppBusinessConfig config,
        string to,
        InteractiveMessage interactive,
        CancellationToken ct)
    {
        if (interactive.Type == "button")
        {
            var buttons = interactive.Action.Buttons?
                .Select(b => (b.Reply.Id, b.Reply.Title))
                .ToList() ?? [];

            await _apiClient.SendInteractiveButtonsAsync(
                config.PhoneNumberId,
                config.AccessToken,
                to,
                interactive.Body.Text,
                buttons,
                interactive.Header?.Text,
                interactive.Footer?.Text,
                ct);
        }
        else if (interactive.Type == "list")
        {
            await _apiClient.SendInteractiveListAsync(
                config.PhoneNumberId,
                config.AccessToken,
                to,
                interactive.Body.Text,
                interactive.Action.Button ?? "Options",
                interactive.Action.Sections ?? [],
                interactive.Header?.Text,
                interactive.Footer?.Text,
                ct);
        }
    }

    private async Task SendAIResponseWithInteractiveAsync(
        int businessId,
        WhatsAppBusinessConfig config,
        string to,
        string responseText,
        AIResponseAction action,
        CancellationToken ct)
    {
        // First send the text response
        await _apiClient.SendTextMessageAsync(
            config.PhoneNumberId,
            config.AccessToken,
            to,
            responseText,
            ct: ct);

        // Then send interactive follow-up based on detected action
        if (action.ShouldShowMainMenu)
        {
            var menu = await _interactiveService.BuildMainMenuAsync(businessId, config.BusinessName, ct);
            await SendInteractiveAsync(config, to, menu, ct);
        }
        else if (action.ShouldShowServices)
        {
            var services = await _interactiveService.BuildServicesListAsync(businessId, ct);
            await SendInteractiveAsync(config, to, services, ct);
        }
    }

    private static void AddWhatsAppMetadata(AIPrompt aiRequest, ParsedWhatsAppMessage message)
    {
        // Phone number is the primary identifier for WhatsApp
        aiRequest.Metadata["customer_phone"] = message.From;
        aiRequest.Metadata["whatsapp_id"] = message.From;

        // Parse name into first/last if possible
        var nameParts = message.CustomerName.Split(' ', 2);
        aiRequest.Metadata["customer_first_name"] = nameParts[0];
        if (nameParts.Length > 1)
        {
            aiRequest.Metadata["customer_last_name"] = nameParts[1];
        }
        aiRequest.Metadata["customer_name"] = message.CustomerName;
    }

    private static AIResponseAction ParseAIResponseForActions(string responseText)
    {
        var action = new AIResponseAction();

        // Simple heuristics to detect if we should show interactive content
        var lowerText = responseText.ToLowerInvariant();

        if (lowerText.Contains("how can i help") || lowerText.Contains("what would you like"))
        {
            action.ShouldShowMainMenu = true;
            action.HasInteractiveContent = true;
        }

        if (lowerText.Contains("here are our services") || lowerText.Contains("available services"))
        {
            action.ShouldShowServices = true;
            action.HasInteractiveContent = true;
        }

        return action;
    }

    private static int EstimateTokens(string? text)
    {
        if (string.IsNullOrEmpty(text)) return 0;
        return (int)Math.Ceiling(text.Length / 4.0) + 4;
    }

    #endregion
}

internal class AIResponseAction
{
    public bool HasInteractiveContent { get; set; }
    public bool ShouldShowMainMenu { get; set; }
    public bool ShouldShowServices { get; set; }
    public bool ShouldShowTimeSlots { get; set; }
}

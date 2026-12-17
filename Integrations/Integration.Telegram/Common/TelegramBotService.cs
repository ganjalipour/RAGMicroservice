using Telegram.Bot;
using Telegram.Bot.Types;
using Telegram.Bot.Types.Enums;
using VatanAI.Integration.Telegram.Models;
using VatanAI.Shared.Grpc.Integrations.AI;

namespace VatanAI.Integration.Telegram.Common;

/// <summary>
/// Orchestrates Telegram message processing by coordinating between
/// ITelegramBotClient, AI service, chat history, and business configuration.
/// This abstraction is justified because it centralizes business logic,
/// keeps controllers thin, and enables unit testing.
/// </summary>
public interface ITelegramBotService
{
    Task<Message> SendMessageAsync(SendMessageRequest request, CancellationToken ct = default);
    Task<List<Message>> BroadcastAsync(BroadcastMessageRequest request, CancellationToken ct = default);
    Task SendBusinessNotificationAsync(BusinessNotificationRequest request, CancellationToken ct = default);
    Task SendAdminEventAsync(AdminEventRequest request, CancellationToken ct = default);
    Task ProcessUpdateAsync(int businessId, Update update, CancellationToken ct = default);
    Task SetWebhookAsync(CancellationToken ct = default);
    Task DeleteWebhookAsync(CancellationToken ct = default);
}

public class TelegramBotService(
    ITelegramBotClient botClient,
    TelegramSettings settings,
    AIService.AIServiceClient aiClient,
    ChatHistory.ChatHistoryClient chatHistoryClient,
    ITelegramConfigService configService,
    ISessionTrackingService sessionTrackingService,
    ILogger<TelegramBotService> logger) : ITelegramBotService
{
    private const int MaxHistoryMessages = 10;
    private const int TypingIntervalMs = 4000;  // Send typing indicator every 4 seconds
    public async Task<Message> SendMessageAsync(SendMessageRequest request, CancellationToken ct = default)
    {
        var parseMode = request.ParseMode?.ToLower() switch
        {
            "html" => ParseMode.Html,
            "markdown" => ParseMode.Markdown,
            "markdownv2" => ParseMode.MarkdownV2,
            _ => ParseMode.None
        };

        return await botClient.SendMessage(
            chatId: request.ChatId,
            text: request.Text,
            parseMode: parseMode,
            linkPreviewOptions: request.DisableLinkPreview ? new LinkPreviewOptions { IsDisabled = true } : null,
            disableNotification: request.DisableNotification,
            replyParameters: request.ReplyToMessageId.HasValue
                ? new ReplyParameters { MessageId = request.ReplyToMessageId.Value }
                : null,
            cancellationToken: ct
        );
    }

    public async Task<List<Message>> BroadcastAsync(BroadcastMessageRequest request, CancellationToken ct = default)
    {
        var messages = new List<Message>();

        foreach (var chatId in request.ChatIds)
        {
            try
            {
                var message = await SendMessageAsync(new SendMessageRequest
                {
                    ChatId = chatId,
                    Text = request.Text,
                    ParseMode = request.ParseMode
                }, ct);
                messages.Add(message);
                await Task.Delay(35, ct); // Rate limiting
            }
            catch (Exception ex)
            {
                logger.LogWarning(ex, "Failed to broadcast to {ChatId}", chatId);
            }
        }

        return messages;
    }

    public async Task SendBusinessNotificationAsync(BusinessNotificationRequest request, CancellationToken ct = default)
    {
        logger.LogInformation("Business notification for {BusinessId}: {Type}", request.BusinessId, request.NotificationType);

        // Get business Telegram config to find owner's chat ID
        var config = await configService.GetConfigAsync(request.BusinessId, ct);
        if (config?.OwnerChatId == null)
        {
            logger.LogWarning("No owner chat ID configured for business {BusinessId}", request.BusinessId);
            return;
        }

        // Format notification message
        var emoji = request.NotificationType.ToLowerInvariant() switch
        {
            "payment" => "💰",
            "order" => "🛒",
            "booking" => "📅",
            "alert" => "⚠️",
            "info" => "ℹ️",
            _ => "📢"
        };

        var message = $"{emoji} *{request.NotificationType}*\n\n{request.Message}";

        // Add extra data if present
        if (request.Data?.Count > 0)
        {
            message += "\n\n" + string.Join("\n", request.Data.Select(kv => $"• {kv.Key}: {kv.Value}"));
        }

        try
        {
            await SendMessageAsync(new SendMessageRequest
            {
                ChatId = config.OwnerChatId.Value,
                Text = message,
                ParseMode = "markdown"
            }, ct);

            logger.LogInformation("Sent notification to business {BusinessId} owner", request.BusinessId);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to send notification to business {BusinessId} owner at {ChatId}",
                request.BusinessId, config.OwnerChatId);
        }
    }

    public async Task SendAdminEventAsync(AdminEventRequest request, CancellationToken ct = default)
    {
        if (settings.AdminNotifications.AdminGroupChatIds.Count == 0) return;

        var message = $"[{request.Severity}] {request.EventType}\n\n{request.Title}\n{request.Description}";

        foreach (var chatId in settings.AdminNotifications.AdminGroupChatIds)
        {
            try
            {
                await SendMessageAsync(new SendMessageRequest { ChatId = chatId, Text = message }, ct);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Failed to send admin event to {ChatId}", chatId);
            }
        }
    }

    public async Task ProcessUpdateAsync(int businessId, Update update, CancellationToken ct = default)
    {
        try
        {
            switch (update.Type)
            {
                case UpdateType.Message when update.Message is { } msg:
                    await HandleMessageAsync(businessId, msg, ct);
                    break;
                case UpdateType.CallbackQuery when update.CallbackQuery is { } cb:
                    await HandleCallbackAsync(cb, ct);
                    break;
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error processing update {UpdateId}", update.Id);
            if (settings.AdminNotifications.NotifyOnErrors)
            {
                await SendAdminEventAsync(new AdminEventRequest
                {
                    EventType = "Error",
                    Title = "Message Processing Error",
                    Description = ex.Message,
                    Severity = "Error",
                    Metadata = new() { ["UpdateId"] = update.Id }
                }, ct);
            }
        }
    }

    public async Task SetWebhookAsync(CancellationToken ct = default)
    {
        await botClient.SetWebhook(url: settings.WebhookUrl, secretToken: settings.SecretToken, cancellationToken: ct);
        logger.LogInformation("Webhook set to {Url}", settings.WebhookUrl);
    }

    public async Task DeleteWebhookAsync(CancellationToken ct = default)
    {
        await botClient.DeleteWebhook(cancellationToken: ct);
        logger.LogInformation("Webhook deleted");
    }

    #region Message Handling

    private async Task HandleMessageAsync(int businessId, Message message, CancellationToken ct)
    {
        var chatId = message.Chat.Id;
        var text = message.Text;

        logger.LogInformation("Message from {UserId} in {ChatType}: Type={MessageType}",
            message.From?.Id, message.Chat.Type, GetMessageType(message));

        if (text?.StartsWith('/') == true)
        {
            await HandleCommandAsync(message, ct);
            return;
        }

        if (message.Chat.Type == ChatType.Private)
        {
            // Route based on message type
            if (message.Voice != null)
                await HandleVoiceMessageAsync(businessId, message, ct);
            else if (message.Audio != null)
                await HandleAudioMessageAsync(businessId, message, ct);
            else if (message.Photo != null && message.Photo.Length > 0)
                await HandlePhotoMessageAsync(businessId, message, ct);
            else if (message.Video != null)
                await HandleVideoMessageAsync(businessId, message, ct);
            else if (message.Document != null)
                await HandleDocumentMessageAsync(businessId, message, ct);
            else if (message.VideoNote != null)
                await HandleVideoNoteMessageAsync(businessId, message, ct);
            else if (!string.IsNullOrEmpty(message.Text))
                await HandlePrivateMessageAsync(businessId, message, ct);
            else
                logger.LogWarning("Unsupported message type from {UserId}", message.From?.Id);
        }
    }

    private static string GetMessageType(Message message)
    {
        if (message.Voice != null) return "Voice";
        if (message.Audio != null) return "Audio";
        if (message.Photo != null) return "Photo";
        if (message.Document != null) return "Document";
        if (message.VideoNote != null) return "VideoNote";
        if (message.Video != null) return "Video";
        if (!string.IsNullOrEmpty(message.Text)) return "Text";
        return "Unknown";
    }

    private async Task HandleCommandAsync(Message message, CancellationToken ct)
    {
        var command = message.Text!.Split(' ')[0].TrimStart('/').ToLower();

        var response = command switch
        {
            "start" => "Welcome to VatanAI. Use /help for commands.",
            "help" => "/start - Start\n/help - Help\n/status - Status",
            "status" => $"Online\nYour ID: {message.From?.Id}\nChat: {message.Chat.Id}",
            _ => null
        };

        if (response != null)
            await botClient.SendMessage(chatId: message.Chat.Id, text: response, cancellationToken: ct);
    }

    private async Task HandlePrivateMessageAsync(int businessId, Message message, CancellationToken ct)
    {
        logger.LogInformation("Private message from {UserId}: {Text}", message.From?.Id, message.Text);
        var userId = message.From?.Id.ToString() ?? "unknown";
        var chatId = message.Chat.Id.ToString();

        // Track session activity for lead capture
        await sessionTrackingService.UpdateActivityAsync(businessId, userId, message.From?.FirstName);

        // Start typing indicator loop - shows "..." while AI processes
        using var typingCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        var typingTask = SendTypingIndicatorLoopAsync(message.Chat.Id, typingCts.Token);

        try
        {
            // Get conversation history using token-based retrieval for optimal context
            var historyRequest = new GetHistoryByTokensRequest
            {
                BusinessId = businessId.ToString(),
                ExternalUserId = userId,
                Channel = "telegram",
                MaxTokens = 4000,      // Max tokens for context
                ReserveTokens = 1000   // Reserve for system prompt and response
            };
            var historyResponse = await chatHistoryClient.GetHistoryByTokensAsync(historyRequest, cancellationToken: ct);

            // Estimate tokens for current message
            var messageTokens = EstimateTokens(message.Text ?? string.Empty);

            // Save user message to history with token count
            await chatHistoryClient.SaveMessageAsync(new SaveMessageRequest
            {
                BusinessId = businessId.ToString(),
                ExternalUserId = userId,
                Channel = "telegram",
                ChatId = chatId,
                Role = "user",
                Content = message.Text ?? string.Empty,
                ExternalMessageId = message.MessageId.ToString(),
                TokenCount = messageTokens
            }, cancellationToken: ct);

            // Build AI request with history
            var aiRequest = new AIPrompt
            {
                BusinessId = businessId.ToString(),
                ConversationId = (int)message.Chat.Id,
                Content = message.Text ?? string.Empty,
                UserId = userId,
                Channel = "telegram",
                MessageId = message.MessageId.ToString(),
                Constraints = new AIPromptConstraints { Temperature = 0.7f, MaxTokens = 1024 }
            };

            // Add metadata for timezone detection
            AddTelegramMetadata(aiRequest, message);

            // Add conversation history
            foreach (var historyMessage in historyResponse.Messages)
            {
                aiRequest.History.Add(new ConversationMessage
                {
                    Role = historyMessage.Role,
                    Content = historyMessage.Content
                });
            }

            var aiResponse = await aiClient.SendMessageAsync(aiRequest, cancellationToken: ct);

            // Stop typing indicator before sending response
            typingCts.Cancel();

            // Check if AI request was successful
            if (aiResponse.Success)
            {
                if (!string.IsNullOrEmpty(aiResponse.ResponseText))
                {
                    await botClient.SendMessage(
                        chatId: message.Chat.Id,
                        text: aiResponse.ResponseText,
                        cancellationToken: ct);

                    // Fire-and-forget: save assistant response to history
                    // User already received response, no need to wait for DB write
                    var responseTokens = EstimateTokens(aiResponse.ResponseText);
                    _ = chatHistoryClient.SaveMessageAsync(new SaveMessageRequest
                    {
                        BusinessId = businessId.ToString(),
                        ExternalUserId = userId,
                        Channel = "telegram",
                        ChatId = chatId,
                        Role = "assistant",
                        Content = aiResponse.ResponseText,
                        TokenCount = responseTokens
                    }, cancellationToken: ct).ResponseAsync.ContinueWith(t =>
                    {
                        if (t.IsFaulted)
                            logger.LogWarning(t.Exception, "Failed to save assistant response to history");
                    }, TaskContinuationOptions.OnlyOnFaulted);
                }
            }
            else
            {
                // AI returned an error - show user-friendly message from AI service
                var errorMessage = GetUserFriendlyErrorMessage(aiResponse);
                logger.LogWarning("AI error for user {UserId}: [{ErrorCode}] {ErrorMessage}",
                    message.From?.Id, aiResponse.ErrorCode, aiResponse.ErrorMessage);

                await botClient.SendMessage(
                    chatId: message.Chat.Id,
                    text: errorMessage,
                    cancellationToken: ct);
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to get AI response for user {UserId}", message.From?.Id);
            await botClient.SendMessage(
                chatId: message.Chat.Id,
                text: "⚠️ Sorry, I'm having trouble connecting to the AI service right now. Please try again later.",
                cancellationToken: ct);
        }
        finally
        {
            // Ensure typing indicator is stopped
            typingCts.Cancel();
            try { await typingTask; } catch { /* ignore */ }
        }
    }

    private static string GetUserFriendlyErrorMessage(AIResponse aiResponse) =>
        aiResponse.UserFriendlyMessage ?? aiResponse.ErrorMessage ?? "⚠️ An error occurred. Please try again.";

    /// <summary>
    /// Estimates token count for text content.
    /// Uses a simple heuristic: ~4 characters per token for English text.
    /// </summary>
    private static int EstimateTokens(string? text)
    {
        if (string.IsNullOrEmpty(text))
            return 0;

        // Simple estimation: characters / 4 + overhead
        return (int)Math.Ceiling(text.Length / 4.0) + 4;
    }

    /// <summary>
    /// Gets the proto MultimodalMode for a business, resolved for the Telegram channel.
    /// Maps from the config enum to the proto enum.
    /// </summary>
    private async Task<Shared.Grpc.Integrations.AI.MultimodalMode> GetProtoMultimodalModeAsync(
        int businessId, CancellationToken ct)
    {
        var mode = await configService.GetMultimodalModeAsync(businessId, "telegram", ct);
        return mode switch
        {
            Shared.Common.Integrations.MultimodalMode.NativePreferred => Shared.Grpc.Integrations.AI.MultimodalMode.NativePreferred,
            Shared.Common.Integrations.MultimodalMode.PreprocessOnly => Shared.Grpc.Integrations.AI.MultimodalMode.PreprocessOnly,
            _ => Shared.Grpc.Integrations.AI.MultimodalMode.Auto  // Default
        };
    }

    private async Task HandleCallbackAsync(CallbackQuery callback, CancellationToken ct)
    {
        logger.LogInformation("Callback from {UserId}: {Data}", callback.From.Id, callback.Data);
        await botClient.AnswerCallbackQuery(callbackQueryId: callback.Id, cancellationToken: ct);

        // TODO: Handle callback actions
    }

    #region Multimedia Handlers

    private async Task HandleVoiceMessageAsync(int businessId, Message message, CancellationToken ct)
    {
        var voice = message.Voice!;
        logger.LogInformation("Voice message from {UserId}: Duration={Duration}s, Size={Size}",
            message.From?.Id, voice.Duration, voice.FileSize);

        // Start typing indicator loop
        using var typingCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        var typingTask = SendTypingIndicatorLoopAsync(message.Chat.Id, typingCts.Token);

        try
        {
            // Get file path from Telegram
            var file = await botClient.GetFile(voice.FileId, ct);

            // Get tenant's multimodal mode preference
            var multimodalMode = await GetProtoMultimodalModeAsync(businessId, ct);

            // Process through RAG media service with cost-optimization hint
            var response = await aiClient.ProcessMediaAsync(new ProcessMediaRequest
            {
                BusinessId = businessId.ToString(),
                BotToken = settings.BotToken,
                AllowNativeAudio = settings.UseNativeMultimodal,  // Cost optimization
                MultimodalMode = multimodalMode,  // Tenant's multimodal preference
                Attachment = new MediaAttachment
                {
                    MediaType = "audio",
                    MimeType = voice.MimeType ?? "audio/ogg",
                    FileName = $"voice_{voice.FileUniqueId}.ogg",
                    FileSize = voice.FileSize ?? 0,
                    TelegramFilePath = file.FilePath ?? string.Empty,
                    TelegramFileId = voice.FileId,
                    Purpose = AttachmentPurpose.Transcribe
                }
            }, cancellationToken: ct);

            typingCts.Cancel();

            if (response.Success)
            {
                // Check if media was processed or deferred for native
                if (!response.WasProcessed && response.PreparedAttachment != null)
                {
                    // Native multimodal path - send directly to AI with audio attachment
                    await ProcessWithNativeMultimodalAsync(businessId, message, null, response.PreparedAttachment, ct);
                }
                else if (!string.IsNullOrEmpty(response.ExtractedText))
                {
                    // Traditional path - send transcribed text to AI
                    await ProcessTranscribedMessageAsync(businessId, message, response.ExtractedText, ct);
                }
            }
            else
            {
                await botClient.SendMessage(
                    chatId: message.Chat.Id,
                    text: $"⚠️ Couldn't process voice message: {response.ErrorMessage ?? "Unknown error"}",
                    replyParameters: new ReplyParameters { MessageId = message.MessageId },
                    cancellationToken: ct);
            }
        }
        finally
        {
            typingCts.Cancel();
            try { await typingTask; } catch { /* ignore */ }
        }
    }

    private async Task HandleAudioMessageAsync(int businessId, Message message, CancellationToken ct)
    {
        var audio = message.Audio!;
        logger.LogInformation("Audio message from {UserId}: {FileName}, Duration={Duration}s",
            message.From?.Id, audio.FileName, audio.Duration);

        using var typingCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        var typingTask = SendTypingIndicatorLoopAsync(message.Chat.Id, typingCts.Token);

        try
        {
            var file = await botClient.GetFile(audio.FileId, ct);

            // Get tenant's multimodal mode preference
            var multimodalMode = await GetProtoMultimodalModeAsync(businessId, ct);

            var response = await aiClient.ProcessMediaAsync(new ProcessMediaRequest
            {
                BusinessId = businessId.ToString(),
                BotToken = settings.BotToken,
                AllowNativeAudio = settings.UseNativeMultimodal,
                MultimodalMode = multimodalMode,  // Tenant's multimodal preference
                Attachment = new MediaAttachment
                {
                    MediaType = "audio",
                    MimeType = audio.MimeType ?? "audio/mpeg",
                    FileName = audio.FileName ?? $"audio_{audio.FileUniqueId}",
                    FileSize = audio.FileSize ?? 0,
                    TelegramFilePath = file.FilePath ?? string.Empty,
                    TelegramFileId = audio.FileId,
                    Purpose = AttachmentPurpose.Transcribe
                }
            }, cancellationToken: ct);

            typingCts.Cancel();

            if (response.Success)
            {
                if (!response.WasProcessed && response.PreparedAttachment != null)
                {
                    await ProcessWithNativeMultimodalAsync(businessId, message, null, response.PreparedAttachment, ct);
                }
                else if (!string.IsNullOrEmpty(response.ExtractedText))
                {
                    await ProcessTranscribedMessageAsync(businessId, message, response.ExtractedText, ct);
                }
            }
            else
            {
                await botClient.SendMessage(
                    chatId: message.Chat.Id,
                    text: $"⚠️ Couldn't process audio: {response.ErrorMessage ?? "Unknown error"}",
                    replyParameters: new ReplyParameters { MessageId = message.MessageId },
                    cancellationToken: ct);
            }
        }
        finally
        {
            typingCts.Cancel();
            try { await typingTask; } catch { /* ignore */ }
        }
    }

    private async Task HandlePhotoMessageAsync(int businessId, Message message, CancellationToken ct)
    {
        // Get the largest photo size
        var photo = message.Photo!.OrderByDescending(p => p.FileSize).First();
        var caption = message.Caption;

        logger.LogInformation("Photo message from {UserId}: {Width}x{Height}, Caption={Caption}",
            message.From?.Id, photo.Width, photo.Height, caption?.Length > 30 ? caption[..30] + "..." : caption);

        using var typingCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        var typingTask = SendTypingIndicatorLoopAsync(message.Chat.Id, typingCts.Token);

        try
        {
            var file = await botClient.GetFile(photo.FileId, ct);

            // Get tenant's multimodal mode preference
            var multimodalMode = await GetProtoMultimodalModeAsync(businessId, ct);

            var response = await aiClient.ProcessMediaAsync(new ProcessMediaRequest
            {
                BusinessId = businessId.ToString(),
                BotToken = settings.BotToken,
                UserQuery = caption ?? "What is in this image?",
                AllowNativeVision = settings.UseNativeMultimodal,  // Cost optimization
                MultimodalMode = multimodalMode,  // Tenant's multimodal preference
                Attachment = new MediaAttachment
                {
                    MediaType = "image",
                    MimeType = "image/jpeg",  // Telegram photos are always JPEG
                    FileName = $"photo_{photo.FileUniqueId}.jpg",
                    FileSize = photo.FileSize ?? 0,
                    TelegramFilePath = file.FilePath ?? string.Empty,
                    TelegramFileId = photo.FileId,
                    Purpose = string.IsNullOrEmpty(caption) ? AttachmentPurpose.Describe : AttachmentPurpose.Analyze
                }
            }, cancellationToken: ct);

            typingCts.Cancel();

            if (response.Success)
            {
                if (!response.WasProcessed && response.PreparedAttachment != null)
                {
                    // Native multimodal path - send image directly to AI
                    await ProcessWithNativeMultimodalAsync(businessId, message, caption ?? "Describe this image", response.PreparedAttachment, ct);
                }
                else
                {
                    var description = response.Description ?? response.ExtractedText ?? "I couldn't analyze this image.";

                    // If user asked a question, send to AI with image context
                    if (!string.IsNullOrEmpty(caption))
                    {
                        await ProcessImageWithContextAsync(businessId, message, caption, description, ct);
                    }
                    else
                    {
                        await botClient.SendMessage(
                            chatId: message.Chat.Id,
                            text: $"📷 {description}",
                            replyParameters: new ReplyParameters { MessageId = message.MessageId },
                            cancellationToken: ct);
                    }
                }
            }
            else
            {
                await botClient.SendMessage(
                    chatId: message.Chat.Id,
                    text: $"⚠️ Couldn't analyze image: {response.ErrorMessage ?? "Unknown error"}",
                    replyParameters: new ReplyParameters { MessageId = message.MessageId },
                    cancellationToken: ct);
            }
        }
        finally
        {
            typingCts.Cancel();
            try { await typingTask; } catch { /* ignore */ }
        }
    }

    private async Task HandleVideoMessageAsync(int businessId, Message message, CancellationToken ct)
    {
        var video = message.Video!;
        var caption = message.Caption;

        logger.LogInformation("Video from {UserId}: {Width}x{Height}, Duration={Duration}s, Size={Size}, MimeType={MimeType}",
            message.From?.Id, video.Width, video.Height, video.Duration, video.FileSize, video.MimeType);

        using var typingCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        var typingTask = SendTypingIndicatorLoopAsync(message.Chat.Id, typingCts.Token);

        try
        {
            var file = await botClient.GetFile(video.FileId, ct);

            // Determine MIME type
            var mimeType = video.MimeType ?? "video/mp4";

            // Get tenant's multimodal mode preference
            var multimodalMode = await GetProtoMultimodalModeAsync(businessId, ct);

            var response = await aiClient.ProcessMediaAsync(new ProcessMediaRequest
            {
                BusinessId = businessId.ToString(),
                BotToken = settings.BotToken,
                UserQuery = caption ?? "What is in this video?",
                AllowNativeVision = true,  // Videos require native multimodal (Gemini)
                MultimodalMode = multimodalMode,  // Tenant's multimodal preference
                Attachment = new MediaAttachment
                {
                    MediaType = "video",
                    MimeType = mimeType,
                    FileName = video.FileName ?? $"video_{video.FileUniqueId}.mp4",
                    FileSize = video.FileSize ?? 0,
                    TelegramFilePath = file.FilePath ?? string.Empty,
                    TelegramFileId = video.FileId,
                    Purpose = string.IsNullOrEmpty(caption) ? AttachmentPurpose.Describe : AttachmentPurpose.Analyze
                }
            }, cancellationToken: ct);

            typingCts.Cancel();

            if (response.Success)
            {
                if (!response.WasProcessed && response.PreparedAttachment != null)
                {
                    // Native multimodal path - send video directly to AI
                    await ProcessWithNativeMultimodalAsync(businessId, message, caption ?? "Describe this video", response.PreparedAttachment, ct);
                }
                else
                {
                    var description = response.Description ?? response.ExtractedText ?? "I couldn't analyze this video.";

                    // If user asked a question, send to AI with video context
                    if (!string.IsNullOrEmpty(caption))
                    {
                        await ProcessImageWithContextAsync(businessId, message, caption, description, ct);
                    }
                    else
                    {
                        await botClient.SendMessage(
                            chatId: message.Chat.Id,
                            text: $"🎬 {description}",
                            replyParameters: new ReplyParameters { MessageId = message.MessageId },
                            cancellationToken: ct);
                    }
                }
            }
            else
            {
                await botClient.SendMessage(
                    chatId: message.Chat.Id,
                    text: $"⚠️ Couldn't analyze video: {response.ErrorMessage ?? "Unknown error"}",
                    replyParameters: new ReplyParameters { MessageId = message.MessageId },
                    cancellationToken: ct);
            }
        }
        finally
        {
            typingCts.Cancel();
            try { await typingTask; } catch { /* ignore */ }
        }
    }

    private async Task HandleDocumentMessageAsync(int businessId, Message message, CancellationToken ct)
    {
        var document = message.Document!;
        var caption = message.Caption;

        logger.LogInformation("Document from {UserId}: {FileName}, Size={Size}, MimeType={MimeType}",
            message.From?.Id, document.FileName, document.FileSize, document.MimeType);

        // Check if it's a supported document type
        var supportedTypes = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "application/pdf",
            "application/vnd.openxmlformats-officedocument.wordprocessingml.document",
            "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
            "application/vnd.ms-excel",
            "text/plain",
            "image/jpeg", "image/png", "image/gif", "image/webp"
        };

        if (!supportedTypes.Contains(document.MimeType ?? ""))
        {
            await botClient.SendMessage(
                chatId: message.Chat.Id,
                text: $"⚠️ Sorry, I don't support {document.MimeType ?? "this file type"} yet. Supported: PDF, DOCX, XLSX, TXT, images.",
                replyParameters: new ReplyParameters { MessageId = message.MessageId },
                cancellationToken: ct);
            return;
        }

        using var typingCts = CancellationTokenSource.CreateLinkedTokenSource(ct);
        var typingTask = SendTypingIndicatorLoopAsync(message.Chat.Id, typingCts.Token);

        try
        {
            var file = await botClient.GetFile(document.FileId, ct);

            var isImage = document.MimeType?.StartsWith("image/") ?? false;
            var purpose = isImage ? AttachmentPurpose.ExtractText : AttachmentPurpose.ExtractText;

            // Get tenant's multimodal mode preference
            var multimodalMode = await GetProtoMultimodalModeAsync(businessId, ct);

            var response = await aiClient.ProcessMediaAsync(new ProcessMediaRequest
            {
                BusinessId = businessId.ToString(),
                BotToken = settings.BotToken,
                UserQuery = caption ?? "Extract the text content from this document",
                MultimodalMode = multimodalMode,  // Tenant's multimodal preference
                Attachment = new MediaAttachment
                {
                    MediaType = isImage ? "image" : "document",
                    MimeType = document.MimeType ?? "application/octet-stream",
                    FileName = document.FileName ?? $"document_{document.FileUniqueId}",
                    FileSize = document.FileSize ?? 0,
                    TelegramFilePath = file.FilePath ?? string.Empty,
                    TelegramFileId = document.FileId,
                    Purpose = purpose
                }
            }, cancellationToken: ct);

            typingCts.Cancel();

            if (response.Success && !string.IsNullOrEmpty(response.ExtractedText))
            {
                // If user has a question about the document, process with AI
                if (!string.IsNullOrEmpty(caption))
                {
                    await ProcessDocumentWithQueryAsync(businessId, message, caption, response.ExtractedText, ct);
                }
                else
                {
                    // Truncate document text for storage
                    var maxDocLength = 4000;
                    var docContent = response.ExtractedText.Length > maxDocLength
                        ? response.ExtractedText[..maxDocLength] + "...[truncated]"
                        : response.ExtractedText;

                    // Save the document content to chat history so follow-up questions have context
                    var userId = message.From?.Id.ToString() ?? "unknown";
                    var chatId = message.Chat.Id.ToString();

                    await chatHistoryClient.SaveMessageAsync(new SaveMessageRequest
                    {
                        BusinessId = businessId.ToString(),
                        ExternalUserId = userId,
                        Channel = "telegram",
                        ChatId = chatId,
                        Role = "user",
                        Content = $"[Document: {document.FileName}]\n\n{docContent}",
                        ExternalMessageId = message.MessageId.ToString(),
                        TokenCount = EstimateTokens(docContent)
                    }, cancellationToken: ct);

                    await botClient.SendMessage(
                        chatId: message.Chat.Id,
                        text: $"📄 Document processed ({response.ExtractedText.Length} chars extracted).\n\nSend a message to ask questions about it.",
                        replyParameters: new ReplyParameters { MessageId = message.MessageId },
                        cancellationToken: ct);
                }
            }
            else
            {
                await botClient.SendMessage(
                    chatId: message.Chat.Id,
                    text: $"⚠️ Couldn't process document: {response.ErrorMessage ?? "Unknown error"}",
                    replyParameters: new ReplyParameters { MessageId = message.MessageId },
                    cancellationToken: ct);
            }
        }
        finally
        {
            typingCts.Cancel();
            try { await typingTask; } catch { /* ignore */ }
        }
    }

    private async Task HandleVideoNoteMessageAsync(int businessId, Message message, CancellationToken ct)
    {
        var videoNote = message.VideoNote!;
        logger.LogInformation("Video note from {UserId}: Duration={Duration}s",
            message.From?.Id, videoNote.Duration);

        // For video notes (circular videos), we can extract audio for transcription
        await botClient.SendMessage(
            chatId: message.Chat.Id,
            text: "🎥 Video notes are not yet supported. Please send a voice message or text instead.",
            replyParameters: new ReplyParameters { MessageId = message.MessageId },
            cancellationToken: ct);
    }

    private async Task ProcessTranscribedMessageAsync(int businessId, Message message, string transcribedText, CancellationToken ct)
    {
        // Show user what was transcribed
        await botClient.SendMessage(
            chatId: message.Chat.Id,
            text: $"🎤 \"{transcribedText}\"",
            replyParameters: new ReplyParameters { MessageId = message.MessageId },
            cancellationToken: ct);

        // Process the transcribed text through AI
        await ProcessTextWithAIAsync(businessId, message, transcribedText, ct);
    }

    private async Task ProcessImageWithContextAsync(int businessId, Message message, string userQuery, string imageDescription, CancellationToken ct)
    {
        // Combine image description with user's question for AI
        var contextualPrompt = $"[Image context: {imageDescription}]\n\nUser's question: {userQuery}";

        await ProcessTextWithAIAsync(businessId, message, contextualPrompt, ct);
    }

    private async Task ProcessDocumentWithQueryAsync(int businessId, Message message, string userQuery, string documentText, CancellationToken ct)
    {
        // Truncate document text if too long
        var maxDocLength = 4000;
        var docContent = documentText.Length > maxDocLength
            ? documentText[..maxDocLength] + "..."
            : documentText;

        var contextualPrompt = $"[Document content:\n{docContent}]\n\nUser's question: {userQuery}";

        await ProcessTextWithAIAsync(businessId, message, contextualPrompt, ct);
    }

    /// <summary>
    /// Process media using native multimodal capabilities (cost-optimized path).
    /// Sends media directly to AI provider instead of pre-processing.
    /// </summary>
    private async Task ProcessWithNativeMultimodalAsync(
        int businessId,
        Message message,
        string? userQuery,
        PreparedAttachment attachment,
        CancellationToken ct)
    {
        var userId = message.From?.Id.ToString() ?? "unknown";
        var chatId = message.Chat.Id.ToString();

        try
        {
            // Get conversation history
            var historyRequest = new GetHistoryByTokensRequest
            {
                BusinessId = businessId.ToString(),
                ExternalUserId = userId,
                Channel = "telegram",
                MaxTokens = 4000,
                ReserveTokens = 1000
            };
            var historyResponse = await chatHistoryClient.GetHistoryByTokensAsync(historyRequest, cancellationToken: ct);

            // Build AI request with native attachment
            var prompt = userQuery ?? (attachment.MediaType == "audio" ? "Listen and respond to this audio" : "Analyze this image");
            var aiRequest = new AIPrompt
            {
                BusinessId = businessId.ToString(),
                ConversationId = (int)message.Chat.Id,
                Content = prompt,
                UserId = userId,
                Channel = "telegram",
                MessageId = message.MessageId.ToString(),
                Constraints = new AIPromptConstraints { Temperature = 0.7f, MaxTokens = 1024 }
            };

            // Add metadata for timezone detection
            AddTelegramMetadata(aiRequest, message);

            // Add native attachment for multimodal processing
            aiRequest.Attachments.Add(new AIAttachment
            {
                MediaType = attachment.MediaType,
                MimeType = attachment.MimeType,
                SignedUrl = attachment.SignedUrl,
                Base64Data = attachment.Base64Data,
                FileName = attachment.FileName,
                FileSize = attachment.FileSize,
                ImageDetail = attachment.ImageDetail
            });

            foreach (var historyMessage in historyResponse.Messages)
            {
                aiRequest.History.Add(new ConversationMessage
                {
                    Role = historyMessage.Role,
                    Content = historyMessage.Content
                });
            }

            // Show user that we're processing (for voice, show listening indicator)
            if (attachment.MediaType == "audio")
            {
                await botClient.SendMessage(
                    chatId: message.Chat.Id,
                    text: "🎤 Listening...",
                    replyParameters: new ReplyParameters { MessageId = message.MessageId },
                    cancellationToken: ct);
            }

            var aiResponse = await aiClient.SendMessageAsync(aiRequest, cancellationToken: ct);

            if (aiResponse.Success && !string.IsNullOrEmpty(aiResponse.ResponseText))
            {
                await botClient.SendMessage(
                    chatId: message.Chat.Id,
                    text: aiResponse.ResponseText,
                    cancellationToken: ct);

                // Save to history
                var messageTokens = EstimateTokens(prompt);
                await chatHistoryClient.SaveMessageAsync(new SaveMessageRequest
                {
                    BusinessId = businessId.ToString(),
                    ExternalUserId = userId,
                    Channel = "telegram",
                    ChatId = chatId,
                    Role = "user",
                    Content = $"[{attachment.MediaType}] {prompt}",
                    ExternalMessageId = message.MessageId.ToString(),
                    TokenCount = messageTokens
                }, cancellationToken: ct);

                var responseTokens = EstimateTokens(aiResponse.ResponseText);
                _ = chatHistoryClient.SaveMessageAsync(new SaveMessageRequest
                {
                    BusinessId = businessId.ToString(),
                    ExternalUserId = userId,
                    Channel = "telegram",
                    ChatId = chatId,
                    Role = "assistant",
                    Content = aiResponse.ResponseText,
                    TokenCount = responseTokens
                }, cancellationToken: ct).ResponseAsync.ContinueWith(t =>
                {
                    if (t.IsFaulted)
                        logger.LogWarning(t.Exception, "Failed to save assistant response to history");
                }, TaskContinuationOptions.OnlyOnFaulted);
            }
            else
            {
                var errorMessage = GetUserFriendlyErrorMessage(aiResponse);
                logger.LogWarning("AI error with native multimodal: [{ErrorCode}] {ErrorMessage}",
                    aiResponse.ErrorCode, aiResponse.ErrorMessage);

                await botClient.SendMessage(
                    chatId: message.Chat.Id,
                    text: errorMessage,
                    cancellationToken: ct);
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to process native multimodal for user {UserId}", message.From?.Id);
            await botClient.SendMessage(
                chatId: message.Chat.Id,
                text: "⚠️ Sorry, I'm having trouble processing this. Please try again later.",
                cancellationToken: ct);
        }
    }

    /// <summary>
    /// Process text content through AI service. Used by both direct text messages and extracted content from media.
    /// </summary>
    private async Task ProcessTextWithAIAsync(int businessId, Message message, string textContent, CancellationToken ct)
    {
        var userId = message.From?.Id.ToString() ?? "unknown";
        var chatId = message.Chat.Id.ToString();

        // Track session activity for lead capture
        await sessionTrackingService.UpdateActivityAsync(businessId, userId, message.From?.FirstName);

        try
        {
            // Get conversation history
            var historyRequest = new GetHistoryByTokensRequest
            {
                BusinessId = businessId.ToString(),
                ExternalUserId = userId,
                Channel = "telegram",
                MaxTokens = 4000,
                ReserveTokens = 1000
            };
            var historyResponse = await chatHistoryClient.GetHistoryByTokensAsync(historyRequest, cancellationToken: ct);

            var messageTokens = EstimateTokens(textContent);

            // Save message to history
            await chatHistoryClient.SaveMessageAsync(new SaveMessageRequest
            {
                BusinessId = businessId.ToString(),
                ExternalUserId = userId,
                Channel = "telegram",
                ChatId = chatId,
                Role = "user",
                Content = textContent,
                ExternalMessageId = message.MessageId.ToString(),
                TokenCount = messageTokens
            }, cancellationToken: ct);

            // Build AI request
            var aiRequest = new AIPrompt
            {
                BusinessId = businessId.ToString(),
                ConversationId = (int)message.Chat.Id,
                Content = textContent,
                UserId = userId,
                Channel = "telegram",
                MessageId = message.MessageId.ToString(),
                Constraints = new AIPromptConstraints { Temperature = 0.7f, MaxTokens = 1024 }
            };

            // Add metadata for timezone detection
            AddTelegramMetadata(aiRequest, message);

            foreach (var historyMessage in historyResponse.Messages)
            {
                aiRequest.History.Add(new ConversationMessage
                {
                    Role = historyMessage.Role,
                    Content = historyMessage.Content
                });
            }

            var aiResponse = await aiClient.SendMessageAsync(aiRequest, cancellationToken: ct);

            if (aiResponse.Success && !string.IsNullOrEmpty(aiResponse.ResponseText))
            {
                await botClient.SendMessage(
                    chatId: message.Chat.Id,
                    text: aiResponse.ResponseText,
                    cancellationToken: ct);

                // Save assistant response
                var responseTokens = EstimateTokens(aiResponse.ResponseText);
                _ = chatHistoryClient.SaveMessageAsync(new SaveMessageRequest
                {
                    BusinessId = businessId.ToString(),
                    ExternalUserId = userId,
                    Channel = "telegram",
                    ChatId = chatId,
                    Role = "assistant",
                    Content = aiResponse.ResponseText,
                    TokenCount = responseTokens
                }, cancellationToken: ct).ResponseAsync.ContinueWith(t =>
                {
                    if (t.IsFaulted)
                        logger.LogWarning(t.Exception, "Failed to save assistant response to history");
                }, TaskContinuationOptions.OnlyOnFaulted);
            }
            else
            {
                var errorMessage = GetUserFriendlyErrorMessage(aiResponse);
                logger.LogWarning("AI error: [{ErrorCode}] {ErrorMessage}", aiResponse.ErrorCode, aiResponse.ErrorMessage);

                await botClient.SendMessage(
                    chatId: message.Chat.Id,
                    text: errorMessage,
                    cancellationToken: ct);
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Failed to process text with AI for user {UserId}", message.From?.Id);
            await botClient.SendMessage(
                chatId: message.Chat.Id,
                text: "⚠️ Sorry, I'm having trouble connecting to the AI service right now. Please try again later.",
                cancellationToken: ct);
        }
    }

    private async Task SendTypingIndicatorLoopAsync(long chatId, CancellationToken ct)
    {
        try
        {
            while (!ct.IsCancellationRequested)
            {
                await botClient.SendChatAction(chatId, ChatAction.Typing, cancellationToken: ct);
                await Task.Delay(TypingIntervalMs, ct);
            }
        }
        catch (OperationCanceledException)
        {
            // Expected when processing completes
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Failed to send typing indicator to {ChatId}", chatId);
        }
    }

    #endregion

    #endregion

    #region Helpers

    /// <summary>
    /// Adds Telegram-specific metadata to AI request for timezone detection and personalization.
    /// Telegram provides: user ID, first name, last name, username, language code.
    /// Note: Telegram doesn't provide phone numbers for privacy.
    /// </summary>
    private static void AddTelegramMetadata(AIPrompt aiRequest, Message message)
    {
        // Telegram user ID - critical for customer identification
        if (message.From?.Id > 0)
        {
            aiRequest.Metadata["telegram_user_id"] = message.From.Id.ToString();
        }

        // First and last name
        if (!string.IsNullOrEmpty(message.From?.FirstName))
        {
            aiRequest.Metadata["customer_first_name"] = message.From.FirstName;
            aiRequest.Metadata["customer_name"] = message.From.FirstName; // For backward compatibility
        }
        if (!string.IsNullOrEmpty(message.From?.LastName))
        {
            aiRequest.Metadata["customer_last_name"] = message.From.LastName;
        }

        // Username (optional, user may not have one)
        if (!string.IsNullOrEmpty(message.From?.Username))
        {
            aiRequest.Metadata["telegram_username"] = message.From.Username;
        }

        // Language code for timezone/country detection
        if (!string.IsNullOrEmpty(message.From?.LanguageCode))
        {
            aiRequest.Metadata["language_code"] = message.From.LanguageCode;
            // Try to map language code to country for timezone detection
            // e.g., "en-US" -> "US", "de" -> "DE"
            var langParts = message.From.LanguageCode.Split('-');
            if (langParts.Length > 1)
            {
                aiRequest.Metadata["customer_country"] = langParts[1].ToUpperInvariant();
            }
        }
    }

    #endregion
}

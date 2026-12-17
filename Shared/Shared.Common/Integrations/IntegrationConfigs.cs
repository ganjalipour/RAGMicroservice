using System.Text.Json;
using System.Text.Json.Serialization;

namespace VatanAI.Shared.Common.Integrations;

/// <summary>
/// Base class for all integration configurations stored as JSON in IntegrationInstance.Configuration
/// </summary>
public abstract class IntegrationConfigBase
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true,
        WriteIndented = false
    };

    /// <summary>
    /// Deserialize JSON configuration to the specified type
    /// </summary>
    public static T? Deserialize<T>(string? json) where T : IntegrationConfigBase
    {
        if (string.IsNullOrWhiteSpace(json))
            return null;

        try
        {
            return JsonSerializer.Deserialize<T>(json, JsonOptions);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <summary>
    /// Serialize the configuration to JSON
    /// </summary>
    public string Serialize() => JsonSerializer.Serialize(this, GetType(), JsonOptions);
}

#region Multimodal Configuration

/// <summary>
/// Controls how multimedia (images, audio, video) is processed before being sent to AI.
/// This setting enables cost vs. quality tradeoffs per tenant.
/// </summary>
public enum MultimodalMode
{
    /// <summary>
    /// Recommended default: Use native multimodal if the provider supports it,
    /// otherwise fall back to RAG preprocessing (transcription/vision description).
    /// Best for paying customers - delivers superior quality, tone/nuance detection, and lower latency.
    /// </summary>
    Auto = 0,

    /// <summary>
    /// Strict native mode: Always try to use native multimodal capabilities.
    /// If the provider doesn't support native processing for the media type, returns an error.
    /// Use for premium tenants who require the highest quality.
    /// </summary>
    NativePreferred = 1,

    /// <summary>
    /// Cost-saving mode: Always preprocess media through RAG (transcription for audio,
    /// description for images/video). Never passes raw media to the AI provider.
    /// Best for internal development, testing, and cost-conscious tenants.
    /// </summary>
    PreprocessOnly = 2
}

#endregion

/// <summary>
/// AI integration configuration
/// </summary>
public class AIIntegrationConfig : IntegrationConfigBase
{
    /// <summary>
    /// Default AI provider: "openai", "anthropic", "gemini", "grok", etc.
    /// </summary>
    [JsonPropertyName("provider")]
    public string Provider { get; set; } = "openai";

    /// <summary>
    /// API key for the default AI provider (can be encrypted/reference to secret)
    /// </summary>
    [JsonPropertyName("apiKey")]
    public string? ApiKey { get; set; }

    /// <summary>
    /// Default model to use: "gpt-4o-mini", "gpt-4", "claude-3-5-sonnet", "gemini-1.5-flash", etc.
    /// </summary>
    [JsonPropertyName("model")]
    public string Model { get; set; } = "gpt-4o-mini";

    /// <summary>
    /// System prompt/persona for the AI
    /// </summary>
    [JsonPropertyName("systemPrompt")]
    public string? SystemPrompt { get; set; }

    /// <summary>
    /// Default temperature (0.0-2.0)
    /// </summary>
    [JsonPropertyName("temperature")]
    public float Temperature { get; set; } = 0.7f;

    /// <summary>
    /// Maximum tokens per response
    /// </summary>
    [JsonPropertyName("maxTokens")]
    public int MaxTokens { get; set; } = 1024;

    /// <summary>
    /// Controls how multimedia (images, audio, video) is processed.
    /// - Auto (default): Use native multimodal if provider supports it, else preprocess via RAG.
    /// - NativePreferred: Always try native; fail if not supported.
    /// - PreprocessOnly: Always preprocess (transcribe/describe) - best for cost control.
    /// </summary>
    [JsonPropertyName("multimodalMode")]
    public MultimodalMode MultimodalMode { get; set; } = MultimodalMode.Auto;

    /// <summary>
    /// RAG (Knowledge Base) configuration for context retrieval
    /// </summary>
    [JsonPropertyName("rag")]
    public RagConfig Rag { get; set; } = new();

    /// <summary>
    /// Per-channel AI configuration overrides.
    /// Key: channel name (e.g., "telegram", "whatsapp", "web")
    /// Value: channel-specific AI settings that override defaults
    /// </summary>
    [JsonPropertyName("channelOverrides")]
    public Dictionary<string, ChannelAIConfig>? ChannelOverrides { get; set; }

    /// <summary>
    /// Resolves the effective configuration for a specific channel.
    /// Falls back to default values if no override exists.
    /// </summary>
    public (string Provider, string? ApiKey, string Model, string? SystemPrompt, float Temperature, int MaxTokens, MultimodalMode MultimodalMode, RagConfig Rag)
        ResolveForChannel(string? channel)
    {
        var channelKey = channel?.ToLowerInvariant();

        if (!string.IsNullOrEmpty(channelKey) &&
            ChannelOverrides?.TryGetValue(channelKey, out var channelConfig) == true)
        {
            return (
                Provider: channelConfig.Provider ?? Provider,
                ApiKey: channelConfig.ApiKey ?? ApiKey,
                Model: channelConfig.Model ?? Model,
                SystemPrompt: channelConfig.SystemPrompt ?? SystemPrompt,
                Temperature: channelConfig.Temperature ?? Temperature,
                MaxTokens: channelConfig.MaxTokens ?? MaxTokens,
                MultimodalMode: channelConfig.MultimodalMode ?? MultimodalMode,
                Rag: channelConfig.Rag ?? Rag
            );
        }

        return (Provider, ApiKey, Model, SystemPrompt, Temperature, MaxTokens, MultimodalMode, Rag);
    }
}

/// <summary>
/// Per-channel AI configuration overrides.
/// All properties are optional - null means use the default from AIIntegrationConfig.
/// </summary>
public class ChannelAIConfig
{
    /// <summary>
    /// Override provider for this channel: "openai", "anthropic", "gemini", "grok"
    /// </summary>
    [JsonPropertyName("provider")]
    public string? Provider { get; set; }

    /// <summary>
    /// Override API key for this channel (if different from default)
    /// </summary>
    [JsonPropertyName("apiKey")]
    public string? ApiKey { get; set; }

    /// <summary>
    /// Override model for this channel: "gpt-4o", "claude-3-5-sonnet", "gemini-1.5-pro"
    /// </summary>
    [JsonPropertyName("model")]
    public string? Model { get; set; }

    /// <summary>
    /// Override system prompt for this channel
    /// </summary>
    [JsonPropertyName("systemPrompt")]
    public string? SystemPrompt { get; set; }

    /// <summary>
    /// Override temperature for this channel
    /// </summary>
    [JsonPropertyName("temperature")]
    public float? Temperature { get; set; }

    /// <summary>
    /// Override max tokens for this channel
    /// </summary>
    [JsonPropertyName("maxTokens")]
    public int? MaxTokens { get; set; }

    /// <summary>
    /// Override multimodal mode for this channel.
    /// Null means use the default from AIIntegrationConfig.
    /// </summary>
    [JsonPropertyName("multimodalMode")]
    public MultimodalMode? MultimodalMode { get; set; }

    /// <summary>
    /// Override RAG settings for this channel.
    /// Null means use the default from AIIntegrationConfig.
    /// </summary>
    [JsonPropertyName("rag")]
    public RagConfig? Rag { get; set; }
}

/// <summary>
/// RAG (Retrieval-Augmented Generation) configuration for knowledge base lookup
/// </summary>
public class RagConfig
{
    /// <summary>
    /// Whether RAG is enabled for this business/channel.
    /// Default: true for production tenants
    /// </summary>
    [JsonPropertyName("enabled")]
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Number of top chunks to retrieve (default: 6)
    /// </summary>
    [JsonPropertyName("topK")]
    public int TopK { get; set; } = 6;

    /// <summary>
    /// Minimum cosine similarity threshold (0-1).
    /// Only chunks with similarity >= this value are included.
    /// Default: 0.75 to avoid irrelevant noise
    /// </summary>
    [JsonPropertyName("minSimilarity")]
    public double MinSimilarity { get; set; } = 0.75;

    /// <summary>
    /// Timeout in milliseconds for RAG query (default: 5000ms)
    /// </summary>
    [JsonPropertyName("timeoutMs")]
    public int TimeoutMs { get; set; } = 5000;

    /// <summary>
    /// Whether to include document file names as source attribution in AI responses
    /// </summary>
    [JsonPropertyName("includeSourceAttribution")]
    public bool IncludeSourceAttribution { get; set; } = true;
}

/// <summary>
/// Telegram integration configuration
/// </summary>
public class TelegramIntegrationConfig : IntegrationConfigBase
{
    /// <summary>
    /// Telegram bot token from BotFather
    /// </summary>
    [JsonPropertyName("botToken")]
    public string? BotToken { get; set; }

    /// <summary>
    /// Webhook URL for receiving updates
    /// </summary>
    [JsonPropertyName("webhookUrl")]
    public string? WebhookUrl { get; set; }

    /// <summary>
    /// Secret token for webhook verification
    /// </summary>
    [JsonPropertyName("secretToken")]
    public string? SecretToken { get; set; }

    /// <summary>
    /// Bot username (without @)
    /// </summary>
    [JsonPropertyName("botUsername")]
    public string? BotUsername { get; set; }

    /// <summary>
    /// Whether to enable AI responses for private messages
    /// </summary>
    [JsonPropertyName("enableAI")]
    public bool EnableAI { get; set; } = true;

    /// <summary>
    /// Telegram chat ID of the business owner for receiving notifications.
    /// Can be obtained by messaging @userinfobot on Telegram.
    /// </summary>
    [JsonPropertyName("ownerChatId")]
    public long? OwnerChatId { get; set; }
}

/// <summary>
/// WhatsApp integration configuration
/// </summary>
public class WhatsAppIntegrationConfig : IntegrationConfigBase
{
    /// <summary>
    /// WhatsApp Business API phone number ID
    /// </summary>
    [JsonPropertyName("phoneNumberId")]
    public string? PhoneNumberId { get; set; }

    /// <summary>
    /// WhatsApp Business API access token
    /// </summary>
    [JsonPropertyName("accessToken")]
    public string? AccessToken { get; set; }

    /// <summary>
    /// Webhook verify token
    /// </summary>
    [JsonPropertyName("verifyToken")]
    public string? VerifyToken { get; set; }

    /// <summary>
    /// WhatsApp Business Account ID (WABA) from Meta. Optional; when set, webhook <c>entry.id</c> must match (extra safety).
    /// </summary>
    [JsonPropertyName("whatsappBusinessAccountId")]
    public string? WhatsappBusinessAccountId { get; set; }

    /// <summary>
    /// Whether to route inbound WhatsApp messages to the AI service when an AI integration exists.
    /// </summary>
    [JsonPropertyName("enableAI")]
    public bool EnableAI { get; set; } = true;
}

/// <summary>
/// Commerce integration configuration
/// </summary>
public class CommerceIntegrationConfig : IntegrationConfigBase
{
    /// <summary>
    /// Currency code (e.g., "USD", "EUR", "IRT")
    /// </summary>
    [JsonPropertyName("currency")]
    public string Currency { get; set; } = "USD";

    /// <summary>
    /// Tax percentage (0-100)
    /// </summary>
    [JsonPropertyName("taxPercent")]
    public decimal TaxPercent { get; set; }

    /// <summary>
    /// Whether inventory tracking is enabled
    /// </summary>
    [JsonPropertyName("trackInventory")]
    public bool TrackInventory { get; set; } = true;
}
/// <summary>
/// Media upload limits configuration for controlling user media uploads
/// </summary>
public class MediaLimitsConfig
{
    /// <summary>
    /// Whether media uploads are enabled at all
    /// </summary>
    [JsonPropertyName("enabled")]
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Whether image uploads are allowed
    /// </summary>
    [JsonPropertyName("allowImages")]
    public bool AllowImages { get; set; } = true;

    /// <summary>
    /// Whether voice/audio uploads are allowed
    /// </summary>
    [JsonPropertyName("allowVoice")]
    public bool AllowVoice { get; set; } = true;

    /// <summary>
    /// Whether file/document uploads are allowed
    /// </summary>
    [JsonPropertyName("allowFiles")]
    public bool AllowFiles { get; set; } = true;

    /// <summary>
    /// Whether video uploads are allowed
    /// </summary>
    [JsonPropertyName("allowVideo")]
    public bool AllowVideo { get; set; } = true;

    /// <summary>
    /// Maximum file size in bytes for images (default: 10MB)
    /// </summary>
    [JsonPropertyName("maxImageSizeBytes")]
    public long MaxImageSizeBytes { get; set; } = 10 * 1024 * 1024;

    /// <summary>
    /// Maximum file size in bytes for voice/audio (default: 25MB)
    /// </summary>
    [JsonPropertyName("maxVoiceSizeBytes")]
    public long MaxVoiceSizeBytes { get; set; } = 25 * 1024 * 1024;

    /// <summary>
    /// Maximum file size in bytes for documents (default: 50MB)
    /// </summary>
    [JsonPropertyName("maxFileSizeBytes")]
    public long MaxFileSizeBytes { get; set; } = 50 * 1024 * 1024;

    /// <summary>
    /// Maximum file size in bytes for videos (default: 50MB)
    /// </summary>
    [JsonPropertyName("maxVideoSizeBytes")]
    public long MaxVideoSizeBytes { get; set; } = 50 * 1024 * 1024;

    /// <summary>
    /// Maximum number of media uploads per user per day (0 = unlimited)
    /// </summary>
    [JsonPropertyName("maxUploadsPerDay")]
    public int MaxUploadsPerDay { get; set; } = 0;

    /// <summary>
    /// Maximum number of media uploads per user per hour (0 = unlimited)
    /// </summary>
    [JsonPropertyName("maxUploadsPerHour")]
    public int MaxUploadsPerHour { get; set; } = 0;

    /// <summary>
    /// Daily token budget for media processing per user (0 = unlimited)
    /// Tokens are estimated based on media type and size
    /// </summary>
    [JsonPropertyName("dailyTokenBudget")]
    public int DailyTokenBudget { get; set; } = 0;

    /// <summary>
    /// Monthly token budget for media processing per user (0 = unlimited)
    /// </summary>
    [JsonPropertyName("monthlyTokenBudget")]
    public int MonthlyTokenBudget { get; set; } = 0;

    /// <summary>
    /// Allowed file extensions for documents (empty = all allowed)
    /// Example: [".pdf", ".doc", ".docx", ".txt"]
    /// </summary>
    [JsonPropertyName("allowedFileExtensions")]
    public List<string>? AllowedFileExtensions { get; set; }

    /// <summary>
    /// Blocked file extensions for documents
    /// Example: [".exe", ".bat", ".sh"]
    /// </summary>
    [JsonPropertyName("blockedFileExtensions")]
    public List<string>? BlockedFileExtensions { get; set; } = [".exe", ".bat", ".sh", ".cmd", ".ps1", ".vbs"];

    /// <summary>
    /// Custom message to show when media is not allowed
    /// </summary>
    [JsonPropertyName("disabledMessage")]
    public string? DisabledMessage { get; set; }

    /// <summary>
    /// Custom message to show when limit is exceeded
    /// </summary>
    [JsonPropertyName("limitExceededMessage")]
    public string? LimitExceededMessage { get; set; }

    /// <summary>
    /// Validates if a specific media type is allowed
    /// </summary>
    public (bool Allowed, string? Reason) IsMediaTypeAllowed(string mediaType)
    {
        if (!Enabled)
            return (false, DisabledMessage ?? "Media uploads are currently disabled.");

        return mediaType.ToLowerInvariant() switch
        {
            "image" or "photo" => AllowImages
                ? (true, null)
                : (false, "Image uploads are not allowed."),
            "voice" or "audio" => AllowVoice
                ? (true, null)
                : (false, "Voice messages are not allowed."),
            "document" or "file" => AllowFiles
                ? (true, null)
                : (false, "File uploads are not allowed."),
            "video" or "video_note" => AllowVideo
                ? (true, null)
                : (false, "Video uploads are not allowed."),
            _ => (true, null) // Allow unknown types by default
        };
    }

    /// <summary>
    /// Validates if a file size is within limits
    /// </summary>
    public (bool Allowed, string? Reason) IsFileSizeAllowed(string mediaType, long sizeBytes)
    {
        var maxSize = mediaType.ToLowerInvariant() switch
        {
            "image" or "photo" => MaxImageSizeBytes,
            "voice" or "audio" => MaxVoiceSizeBytes,
            "document" or "file" => MaxFileSizeBytes,
            "video" or "video_note" => MaxVideoSizeBytes,
            _ => MaxFileSizeBytes
        };

        if (maxSize > 0 && sizeBytes > maxSize)
        {
            var maxSizeMB = maxSize / (1024.0 * 1024.0);
            return (false, $"File size exceeds the maximum allowed size of {maxSizeMB:F1}MB.");
        }

        return (true, null);
    }

    /// <summary>
    /// Validates if a file extension is allowed
    /// </summary>
    public (bool Allowed, string? Reason) IsFileExtensionAllowed(string? fileName)
    {
        if (string.IsNullOrEmpty(fileName))
            return (true, null);

        var extension = Path.GetExtension(fileName)?.ToLowerInvariant();
        if (string.IsNullOrEmpty(extension))
            return (true, null);

        // Check blocked extensions
        if (BlockedFileExtensions?.Contains(extension) == true)
            return (false, $"Files with extension '{extension}' are not allowed.");

        // Check allowed extensions (if specified)
        if (AllowedFileExtensions?.Count > 0 && !AllowedFileExtensions.Contains(extension))
            return (false, $"Only files with extensions {string.Join(", ", AllowedFileExtensions)} are allowed.");

        return (true, null);
    }
}

#region Vapi Voice Configuration

/// <summary>
/// Voice (Vapi) integration configuration
/// Stores phone number info and assistant configuration for voice calls
/// </summary>
public class VoiceIntegrationConfig : IntegrationConfigBase
{
    /// <summary>
    /// Phone number in E.164 format (e.g., "+14155552671")
    /// </summary>
    [JsonPropertyName("phoneNumber")]
    public string? PhoneNumber { get; set; }

    /// <summary>
    /// Vapi phone number ID for faster lookup
    /// </summary>
    [JsonPropertyName("vapiPhoneId")]
    public string? VapiPhoneId { get; set; }

    /// <summary>
    /// Assistant configuration for Vapi
    /// </summary>
    [JsonPropertyName("assistantConfig")]
    public VapiAssistantConfig? AssistantConfig { get; set; }
}

/// <summary>
/// Full Vapi assistant configuration
/// </summary>
public class VapiAssistantConfig
{
    /// <summary>
    /// Display name of the assistant
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// First message spoken when call connects
    /// </summary>
    [JsonPropertyName("firstMessage")]
    public string? FirstMessage { get; set; }

    /// <summary>
    /// Model configuration (provider, model name, system prompt, etc.)
    /// </summary>
    [JsonPropertyName("model")]
    public VapiModelConfig? Model { get; set; }

    /// <summary>
    /// Voice configuration (provider, voice ID, speed, etc.)
    /// </summary>
    [JsonPropertyName("voice")]
    public VapiVoiceConfig? Voice { get; set; }

    /// <summary>
    /// Transcriber configuration (provider, model, language)
    /// </summary>
    [JsonPropertyName("transcriber")]
    public VapiTranscriberConfig? Transcriber { get; set; }

    /// <summary>
    /// Plan for when assistant starts speaking
    /// </summary>
    [JsonPropertyName("startSpeakingPlan")]
    public VapiStartSpeakingPlan? StartSpeakingPlan { get; set; }

    /// <summary>
    /// Plan for when assistant stops speaking (interruption handling)
    /// </summary>
    [JsonPropertyName("stopSpeakingPlan")]
    public VapiStopSpeakingPlan? StopSpeakingPlan { get; set; }

    /// <summary>
    /// How long to wait for user input before considering silence (seconds)
    /// </summary>
    [JsonPropertyName("silenceTimeoutSeconds")]
    public int? SilenceTimeoutSeconds { get; set; }

    /// <summary>
    /// Maximum duration of the call (seconds)
    /// </summary>
    [JsonPropertyName("maxDurationSeconds")]
    public int? MaxDurationSeconds { get; set; }

    /// <summary>
    /// Background sound to play during call: "off", "office", "cafe"
    /// </summary>
    [JsonPropertyName("backgroundSound")]
    public string? BackgroundSound { get; set; }

    /// <summary>
    /// Delay before assistant responds (seconds, 0-1.0)
    /// </summary>
    [JsonPropertyName("responseDelaySeconds")]
    public double? ResponseDelaySeconds { get; set; }

    /// <summary>
    /// Delay before making LLM request (seconds, 0-1.0)
    /// </summary>
    [JsonPropertyName("llmRequestDelaySeconds")]
    public double? LlmRequestDelaySeconds { get; set; }

    /// <summary>
    /// Whether to enable the end call function for AI
    /// </summary>
    [JsonPropertyName("endCallFunctionEnabled")]
    public bool? EndCallFunctionEnabled { get; set; }

    /// <summary>
    /// Conversation hooks for handling silence timeouts and other events.
    /// If null, default hooks will be used.
    /// </summary>
    [JsonPropertyName("conversationHooks")]
    public VapiConversationHooksConfig? ConversationHooks { get; set; }
}

/// <summary>
/// LLM/Model configuration for Vapi
/// </summary>
public class VapiModelConfig
{
    /// <summary>
    /// Model provider: "openai", "anthropic", "groq", "google"
    /// </summary>
    [JsonPropertyName("provider")]
    public string Provider { get; set; } = "openai";

    /// <summary>
    /// Model name: "gpt-4o-mini", "gpt-4o", "claude-3-sonnet", etc.
    /// </summary>
    [JsonPropertyName("model")]
    public string Model { get; set; } = "gpt-4o-mini";

    /// <summary>
    /// System prompt for the assistant
    /// </summary>
    [JsonPropertyName("systemPrompt")]
    public string? SystemPrompt { get; set; }

    /// <summary>
    /// Temperature for LLM responses (0.0 - 2.0)
    /// </summary>
    [JsonPropertyName("temperature")]
    public double? Temperature { get; set; }

    /// <summary>
    /// Maximum tokens for response
    /// </summary>
    [JsonPropertyName("maxTokens")]
    public int? MaxTokens { get; set; }
}

/// <summary>
/// Voice/TTS configuration for Vapi
/// </summary>
public class VapiVoiceConfig
{
    /// <summary>
    /// Voice provider: "azure", "11labs", "openai", "playht"
    /// </summary>
    [JsonPropertyName("provider")]
    public string Provider { get; set; } = "azure";

    /// <summary>
    /// Voice ID specific to the provider
    /// </summary>
    [JsonPropertyName("voiceId")]
    public string VoiceId { get; set; } = "en-US-JennyMultilingualNeural";

    /// <summary>
    /// Speech speed multiplier (0.5 - 2.0)
    /// </summary>
    [JsonPropertyName("speed")]
    public double? Speed { get; set; }

    /// <summary>
    /// Voice stability (11labs specific, 0.0 - 1.0)
    /// </summary>
    [JsonPropertyName("stability")]
    public double? Stability { get; set; }

    /// <summary>
    /// Similarity boost (11labs specific, 0.0 - 1.0)
    /// </summary>
    [JsonPropertyName("similarityBoost")]
    public double? SimilarityBoost { get; set; }
}

/// <summary>
/// Transcriber/STT configuration for Vapi
/// </summary>
public class VapiTranscriberConfig
{
    /// <summary>
    /// Transcriber provider: "deepgram", "google", "assembly-ai"
    /// </summary>
    [JsonPropertyName("provider")]
    public string Provider { get; set; } = "deepgram";

    /// <summary>
    /// Transcriber model: "nova-2", "latest", "best"
    /// </summary>
    [JsonPropertyName("model")]
    public string Model { get; set; } = "nova-2";

    /// <summary>
    /// Language code: "en", "multi", "de", "es", etc.
    /// "multi" enables automatic language detection
    /// </summary>
    [JsonPropertyName("language")]
    public string Language { get; set; } = "multi";
}

/// <summary>
/// Configuration for when assistant starts speaking
/// </summary>
public class VapiStartSpeakingPlan
{
    /// <summary>
    /// Wait time in seconds before assistant starts speaking (0.0 - 1.0)
    /// </summary>
    [JsonPropertyName("waitSeconds")]
    public double? WaitSeconds { get; set; }

    /// <summary>
    /// Smart endpointing provider: "livekit", "vapi", "off"
    /// </summary>
    [JsonPropertyName("smartEndpointingProvider")]
    public string? SmartEndpointingProvider { get; set; }
}

/// <summary>
/// Configuration for when assistant stops speaking (interruption handling)
/// </summary>
public class VapiStopSpeakingPlan
{
    /// <summary>
    /// Number of words to trigger stop (0 = any sound triggers stop)
    /// </summary>
    [JsonPropertyName("numWords")]
    public int? NumWords { get; set; }

    /// <summary>
    /// Seconds of voice needed to trigger stop
    /// </summary>
    [JsonPropertyName("voiceSeconds")]
    public double? VoiceSeconds { get; set; }

    /// <summary>
    /// Seconds to wait before resuming after interruption
    /// </summary>
    [JsonPropertyName("backoffSeconds")]
    public double? BackoffSeconds { get; set; }
}

/// <summary>
/// Configuration for conversation hooks (silence handling, etc.)
/// </summary>
public class VapiConversationHooksConfig
{
    /// <summary>
    /// Whether conversation hooks are enabled. Default: true
    /// </summary>
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; set; }

    /// <summary>
    /// Gentle check hook - first response to silence
    /// </summary>
    [JsonPropertyName("gentleCheck")]
    public VapiSilenceHookConfig? GentleCheck { get; set; }

    /// <summary>
    /// Offer help hook - second response to continued silence
    /// </summary>
    [JsonPropertyName("offerHelp")]
    public VapiSilenceHookConfig? OfferHelp { get; set; }

    /// <summary>
    /// Graceful goodbye hook - final response before ending call
    /// </summary>
    [JsonPropertyName("gracefulGoodbye")]
    public VapiSilenceHookConfig? GracefulGoodbye { get; set; }
}

/// <summary>
/// Configuration for a single silence hook
/// </summary>
public class VapiSilenceHookConfig
{
    /// <summary>
    /// Whether this hook is enabled. Default: true
    /// </summary>
    [JsonPropertyName("enabled")]
    public bool? Enabled { get; set; }

    /// <summary>
    /// Seconds of silence before triggering this hook
    /// </summary>
    [JsonPropertyName("timeoutSeconds")]
    public int? TimeoutSeconds { get; set; }

    /// <summary>
    /// Custom prompt for this hook. If null, default prompt is used.
    /// </summary>
    [JsonPropertyName("prompt")]
    public string? Prompt { get; set; }
}

#endregion

#region Email Configuration

/// <summary>
/// Email integration configuration - stores email provider settings for a business.
/// Supports multiple providers (SendGrid, SMTP, Mailgun, SES, etc.)
/// </summary>
public class EmailIntegrationConfig : IntegrationConfigBase
{
    /// <summary>
    /// API key or credentials for the email provider.
    /// For SMTP, use format: "smtp://user:pass@host:port"
    /// </summary>
    [JsonPropertyName("apiKey")]
    public string? ApiKey { get; set; }

    /// <summary>
    /// Sender email address (must be verified with the provider).
    /// </summary>
    [JsonPropertyName("senderEmail")]
    public string? SenderEmail { get; set; }

    /// <summary>
    /// Sender display name.
    /// </summary>
    [JsonPropertyName("senderName")]
    public string? SenderName { get; set; }

    /// <summary>
    /// Reply-to email address (optional).
    /// </summary>
    [JsonPropertyName("replyToEmail")]
    public string? ReplyToEmail { get; set; }

    /// <summary>
    /// Whether to use HTML formatting in emails.
    /// </summary>
    [JsonPropertyName("useHtml")]
    public bool UseHtml { get; set; } = true;

    /// <summary>
    /// Email template IDs for specific notification types.
    /// Key: notification type (handoff, reminder, confirmation)
    /// Value: provider-specific template ID
    /// </summary>
    [JsonPropertyName("templateIds")]
    public Dictionary<string, string>? TemplateIds { get; set; }
}

#endregion

#region Booking Configuration

/// <summary>
/// Booking integration configuration - controls appointment booking behavior per business
/// </summary>
public class BookingIntegrationConfig : IntegrationConfigBase
{
    /// <summary>
    /// Whether booking requires business confirmation or is auto-confirmed
    /// </summary>
    [JsonPropertyName("requireConfirmation")]
    public bool RequireConfirmation { get; set; } = false;

    /// <summary>
    /// Whether clients can cancel appointments
    /// </summary>
    [JsonPropertyName("allowClientCancellation")]
    public bool AllowClientCancellation { get; set; } = true;

    /// <summary>
    /// Minimum hours before appointment to allow cancellation (0 = anytime)
    /// </summary>
    [JsonPropertyName("cancellationWindowHours")]
    public int CancellationWindowHours { get; set; } = 24;

    /// <summary>
    /// Whether clients can reschedule appointments
    /// </summary>
    [JsonPropertyName("allowClientReschedule")]
    public bool AllowClientReschedule { get; set; } = true;

    /// <summary>
    /// How far in advance can appointments be booked (days)
    /// </summary>
    [JsonPropertyName("maxAdvanceBookingDays")]
    public int MaxAdvanceBookingDays { get; set; } = 30;

    /// <summary>
    /// Minimum hours before appointment time to book
    /// </summary>
    [JsonPropertyName("minAdvanceBookingHours")]
    public int MinAdvanceBookingHours { get; set; } = 1;

    /// <summary>
    /// Timezone for the business (IANA format, e.g., "America/New_York")
    /// </summary>
    [JsonPropertyName("timezone")]
    public string Timezone { get; set; } = "UTC";

    /// <summary>
    /// Send reminder notifications
    /// </summary>
    [JsonPropertyName("sendReminders")]
    public bool SendReminders { get; set; } = true;

    /// <summary>
    /// Hours before appointment to send reminder
    /// </summary>
    [JsonPropertyName("reminderHoursBefore")]
    public int ReminderHoursBefore { get; set; } = 24;

    /// <summary>
    /// Default service duration in minutes (used when service duration not specified)
    /// </summary>
    [JsonPropertyName("defaultServiceDurationMinutes")]
    public int DefaultServiceDurationMinutes { get; set; } = 60;

    /// <summary>
    /// Maximum appointments per client per day (0 = unlimited)
    /// </summary>
    [JsonPropertyName("maxAppointmentsPerClientPerDay")]
    public int MaxAppointmentsPerClientPerDay { get; set; } = 0;
}

#endregion
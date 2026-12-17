using Microsoft.AspNetCore.Mvc;
using System.Text.Json;
using VatanAI.Integration.WhatsApp.Models;
using VatanAI.Integration.WhatsApp.Services;

namespace VatanAI.Integration.WhatsApp.Controllers;

/// <summary>
/// Controller for handling WhatsApp Cloud API webhooks.
/// Use <c>GET/POST .../webhook/{{businessId}}</c> when Meta is configured per-tenant, or
/// <c>GET/POST .../webhook</c> (no id) for a single Meta callback URL — Core resolves the tenant by <c>phone_number_id</c>.
/// </summary>
[ApiController]
[Route("whatsapp/webhook")]
public class WebhookController : ControllerBase
{
    private static readonly JsonSerializerOptions WebhookJsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly IServiceScopeFactory _scopeFactory;
    private readonly ILogger<WebhookController> _logger;

    public WebhookController(
        IServiceScopeFactory scopeFactory,
        ILogger<WebhookController> logger)
    {
        _scopeFactory = scopeFactory;
        _logger = logger;
    }

    private (IWhatsAppConfigService config, IWhatsAppBotService bot) ResolveServices(IServiceScope scope)
    {
        return (
            scope.ServiceProvider.GetRequiredService<IWhatsAppConfigService>(),
            scope.ServiceProvider.GetRequiredService<IWhatsAppBotService>()
        );
    }

    /// <summary>
    /// Webhook verification endpoint (GET) - required by Meta for webhook setup
    /// </summary>
    /// <param name="businessId">Business ID from the URL path</param>
    /// <param name="mode">hub.mode - should be "subscribe"</param>
    /// <param name="token">hub.verify_token - must match our configured verify token</param>
    /// <param name="challenge">hub.challenge - return this to verify</param>
    [HttpGet("{businessId:int}")]
    public async Task<IActionResult> VerifyWebhook(
        int businessId,
        [FromQuery(Name = "hub.mode")] string? mode,
        [FromQuery(Name = "hub.verify_token")] string? token,
        [FromQuery(Name = "hub.challenge")] string? challenge)
    {
        _logger.LogInformation("Webhook verification request for business {BusinessId}: mode={Mode}",
            businessId, mode);

        if (mode != "subscribe")
        {
            _logger.LogWarning("Invalid hub.mode: {Mode}", mode);
            return BadRequest("Invalid mode");
        }

        if (string.IsNullOrEmpty(challenge))
        {
            _logger.LogWarning("Missing hub.challenge");
            return BadRequest("Missing challenge");
        }

        try
        {
            using var scope = _scopeFactory.CreateScope();
            var (configService, _) = ResolveServices(scope);
            var config = await configService.GetConfigAsync(businessId);

            if (config == null)
            {
                _logger.LogWarning("No WhatsApp config found for business {BusinessId}", businessId);
                return NotFound("Business not configured");
            }

            if (token != config.VerifyToken)
            {
                _logger.LogWarning("Invalid verify token for business {BusinessId}", businessId);
                return Unauthorized("Invalid verify token");
            }

            _logger.LogInformation("Webhook verified successfully for business {BusinessId}", businessId);
            return Ok(challenge);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error verifying webhook for business {BusinessId}", businessId);
            return StatusCode(500, "Internal error");
        }
    }

    /// <summary>
    /// Webhook endpoint for receiving messages (POST)
    /// </summary>
    [HttpPost("{businessId:int}")]
    public IActionResult ReceiveWebhook(int businessId, [FromBody] JsonElement payload)
    {
        // Copy body before returning: JsonElement is tied to the request scope, and the request
        // CancellationToken can cancel Task.Run before work starts once the response is sent.
        string rawJson;
        try
        {
            rawJson = payload.GetRawText();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to read WhatsApp webhook body for business {BusinessId}", businessId);
            return BadRequest();
        }

        _logger.LogInformation(
            "WhatsApp webhook POST accepted for business {BusinessId}, body length {Length}",
            businessId,
            rawJson.Length);

        var scopeFactory = _scopeFactory;
        _ = Task.Run(async () =>
        {
            try
            {
                using var scope = scopeFactory.CreateScope();
                var (configService, botService) = ResolveServices(scope);
                await ProcessWebhookAsync(businessId, rawJson, configService, botService);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing webhook for business {BusinessId}", businessId);
            }
        });

        return Ok();
    }

    /// <summary>
    /// Global webhook endpoint (without business ID) - routes based on phone_number_id
    /// </summary>
    [HttpGet]
    public async Task<IActionResult> VerifyGlobalWebhook(
        [FromQuery(Name = "hub.mode")] string? mode,
        [FromQuery(Name = "hub.verify_token")] string? token,
        [FromQuery(Name = "hub.challenge")] string? challenge)
    {
        _logger.LogInformation("Global webhook verification request: mode={Mode}", mode);

        if (mode != "subscribe" || string.IsNullOrEmpty(challenge))
        {
            return BadRequest("Invalid request");
        }

        // Use WHATSAPP_VERIFY_TOKEN env var, or fall back to the DB verify token of business 1
        var systemVerifyToken = Environment.GetEnvironmentVariable("WHATSAPP_VERIFY_TOKEN");

        if (string.IsNullOrEmpty(systemVerifyToken))
        {
            using var scope = _scopeFactory.CreateScope();
            var (configService, _) = ResolveServices(scope);
            var config = await configService.GetConfigAsync(1);
            systemVerifyToken = config?.VerifyToken;
        }

        if (string.IsNullOrEmpty(systemVerifyToken))
        {
            _logger.LogWarning("No verify token available (env WHATSAPP_VERIFY_TOKEN not set and no DB fallback)");
            return StatusCode(500, "System not configured");
        }

        if (token != systemVerifyToken)
        {
            _logger.LogWarning("Invalid system verify token");
            return Unauthorized("Invalid verify token");
        }

        _logger.LogInformation("Global webhook verified successfully");
        return Ok(challenge);
    }

    /// <summary>
    /// Global webhook endpoint for receiving messages - routes based on phone_number_id
    /// </summary>
    [HttpPost]
    public IActionResult ReceiveGlobalWebhook([FromBody] JsonElement payload)
    {
        string rawJson;
        try
        {
            rawJson = payload.GetRawText();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to read global WhatsApp webhook body");
            return BadRequest();
        }

        _logger.LogInformation(
            "WhatsApp global webhook POST accepted, body length {Length}",
            rawJson.Length);

        var scopeFactory = _scopeFactory;
        _ = Task.Run(async () =>
        {
            try
            {
                using var scope = scopeFactory.CreateScope();
                var (configService, botService) = ResolveServices(scope);
                await ProcessGlobalWebhookAsync(rawJson, configService, botService);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing global webhook");
            }
        });

        return Ok();
    }

    private async Task ProcessWebhookAsync(int businessId, string rawJson,
        IWhatsAppConfigService configService, IWhatsAppBotService botService)
    {
        var webhookPayload = ParseWebhookPayload(rawJson);
        if (webhookPayload == null) return;

        var config = await configService.GetConfigAsync(businessId);
        if (config == null)
        {
            _logger.LogWarning("No config found for business {BusinessId}", businessId);
            return;
        }

        await ProcessWebhookPayloadAsync(businessId, config, webhookPayload, botService);
    }

    private async Task ProcessGlobalWebhookAsync(string rawJson,
        IWhatsAppConfigService configService, IWhatsAppBotService botService)
    {
        var webhookPayload = ParseWebhookPayload(rawJson);
        if (webhookPayload == null) return;

        foreach (var entry in webhookPayload.Entry)
        {
            foreach (var change in entry.Changes)
            {
                if (change.Field != "messages") continue;

                var phoneNumberId = change.Value.Metadata?.PhoneNumberId;
                if (string.IsNullOrEmpty(phoneNumberId))
                {
                    _logger.LogWarning("No phone_number_id in webhook");
                    continue;
                }

                var config = await configService.GetConfigByPhoneNumberIdAsync(phoneNumberId);
                if (config == null)
                {
                    _logger.LogWarning("No business found for phone_number_id {PhoneNumberId}", phoneNumberId);
                    continue;
                }

                await ProcessWebhookPayloadAsync(config.BusinessId, config, webhookPayload, botService);
            }
        }
    }

    private async Task ProcessWebhookPayloadAsync(
        int businessId,
        WhatsAppBusinessConfig config,
        WebhookPayload webhookPayload,
        IWhatsAppBotService botService)
    {
        foreach (var entry in webhookPayload.Entry)
        {
            if (!string.IsNullOrEmpty(config.WhatsappBusinessAccountId) &&
                !string.Equals(entry.Id, config.WhatsappBusinessAccountId, StringComparison.Ordinal))
            {
                _logger.LogWarning(
                    "Skipping webhook entry: WABA id {Waba} does not match configured {Expected} for business {BusinessId}",
                    entry.Id,
                    config.WhatsappBusinessAccountId,
                    businessId);
                continue;
            }

            foreach (var change in entry.Changes)
            {
                if (change.Field != "messages") continue;

                if (change.Value.Messages != null)
                {
                    foreach (var message in change.Value.Messages)
                    {
                        var contact = change.Value.Contacts?.FirstOrDefault(c => c.WaId == message.From);
                        var parsedMessage = ParseMessage(message, contact, change.Value.Metadata);
                        await botService.ProcessMessageAsync(businessId, config, parsedMessage);
                    }
                }

                if (change.Value.Statuses != null)
                {
                    foreach (var status in change.Value.Statuses)
                    {
                        await botService.ProcessStatusUpdateAsync(businessId, status);
                    }
                }
            }
        }
    }

    private WebhookPayload? ParseWebhookPayload(string rawJson)
    {
        if (string.IsNullOrWhiteSpace(rawJson))
            return null;

        try
        {
            _logger.LogDebug("Deserializing webhook payload, length {Length}", rawJson.Length);
            return JsonSerializer.Deserialize<WebhookPayload>(rawJson, WebhookJsonOptions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to parse webhook payload");
            return null;
        }
    }

    private ParsedWhatsAppMessage ParseMessage(
        IncomingMessage message,
        WebhookContact? contact,
        WebhookMetadata? metadata)
    {
        // Determine message type and extract type-specific fields
        var (messageType, textContent, mediaId, mediaMimeType, caption, interactiveId, interactiveTitle, location) =
            message.Type.ToLowerInvariant() switch
            {
                "text" => (
                    WhatsAppMessageType.Text,
                    message.Text?.Body,
                    (string?)null, (string?)null, (string?)null, (string?)null, (string?)null, (LocationContent?)null),

                "image" => (
                    WhatsAppMessageType.Image,
                    (string?)null,
                    message.Image?.Id, message.Image?.MimeType, message.Image?.Caption,
                    (string?)null, (string?)null, (LocationContent?)null),

                "audio" => (
                    WhatsAppMessageType.Audio,
                    (string?)null,
                    message.Audio?.Id, message.Audio?.MimeType, (string?)null,
                    (string?)null, (string?)null, (LocationContent?)null),

                "video" => (
                    WhatsAppMessageType.Video,
                    (string?)null,
                    message.Video?.Id, message.Video?.MimeType, message.Video?.Caption,
                    (string?)null, (string?)null, (LocationContent?)null),

                "document" => (
                    WhatsAppMessageType.Document,
                    (string?)null,
                    message.Document?.Id, message.Document?.MimeType, message.Document?.Caption,
                    (string?)null, (string?)null, (LocationContent?)null),

                "location" => (
                    WhatsAppMessageType.Location,
                    (string?)null,
                    (string?)null, (string?)null, (string?)null,
                    (string?)null, (string?)null, message.Location),

                "interactive" when message.Interactive?.Type == "button_reply" => (
                    WhatsAppMessageType.InteractiveButtonReply,
                    (string?)null,
                    (string?)null, (string?)null, (string?)null,
                    message.Interactive.ButtonReply?.Id, message.Interactive.ButtonReply?.Title, (LocationContent?)null),

                "interactive" when message.Interactive?.Type == "list_reply" => (
                    WhatsAppMessageType.InteractiveListReply,
                    (string?)null,
                    (string?)null, (string?)null, (string?)null,
                    message.Interactive.ListReply?.Id, message.Interactive.ListReply?.Title, (LocationContent?)null),

                "button" => (
                    WhatsAppMessageType.ButtonReply,
                    (string?)null,
                    (string?)null, (string?)null, (string?)null,
                    message.Button?.Payload, message.Button?.Text, (LocationContent?)null),

                _ => (
                    WhatsAppMessageType.Unknown,
                    (string?)null,
                    (string?)null, (string?)null, (string?)null,
                    (string?)null, (string?)null, (LocationContent?)null)
            };

        if (messageType == WhatsAppMessageType.Unknown)
        {
            _logger.LogWarning("Unknown message type: {Type}", message.Type);
        }

        return new ParsedWhatsAppMessage
        {
            MessageId = message.Id,
            From = message.From,
            CustomerName = contact?.Profile?.Name ?? message.From,
            PhoneNumberId = metadata?.PhoneNumberId ?? string.Empty,
            Timestamp = DateTimeOffset.FromUnixTimeSeconds(long.Parse(message.Timestamp)).UtcDateTime,
            ReplyToMessageId = message.Context?.Id,
            Type = messageType,
            TextContent = textContent,
            MediaId = mediaId,
            MediaMimeType = mediaMimeType,
            Caption = caption,
            InteractiveId = interactiveId,
            InteractiveTitle = interactiveTitle,
            Location = location
        };
    }
}

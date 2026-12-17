using Microsoft.Extensions.Options;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using VatanAI.Integration.WhatsApp.Models;

namespace VatanAI.Integration.WhatsApp.Services;

/// <summary>
/// Configuration for WhatsApp Cloud API
/// </summary>
public class WhatsAppApiSettings
{
    public string GraphApiVersion { get; set; } = "v22.0";
    public string GraphApiBaseUrl { get; set; } = "https://graph.facebook.com";
}

/// <summary>
/// Client for WhatsApp Cloud API (Meta Graph API)
/// </summary>
public interface IWhatsAppApiClient
{
    /// <summary>
    /// Send a plain text message
    /// </summary>
    Task<SendMessageResponse?> SendTextMessageAsync(
        string phoneNumberId,
        string accessToken,
        string to,
        string text,
        string? replyToMessageId = null,
        CancellationToken ct = default);

    /// <summary>
    /// Send an interactive button message (up to 3 buttons)
    /// </summary>
    Task<SendMessageResponse?> SendInteractiveButtonsAsync(
        string phoneNumberId,
        string accessToken,
        string to,
        string bodyText,
        List<(string id, string title)> buttons,
        string? headerText = null,
        string? footerText = null,
        CancellationToken ct = default);

    /// <summary>
    /// Send an interactive list message
    /// </summary>
    Task<SendMessageResponse?> SendInteractiveListAsync(
        string phoneNumberId,
        string accessToken,
        string to,
        string bodyText,
        string buttonText,
        List<InteractiveSection> sections,
        string? headerText = null,
        string? footerText = null,
        CancellationToken ct = default);

    /// <summary>
    /// Send a template message (for proactive/marketing messages)
    /// </summary>
    Task<SendMessageResponse?> SendTemplateMessageAsync(
        string phoneNumberId,
        string accessToken,
        string to,
        string templateName,
        string languageCode,
        List<string>? bodyParameters = null,
        CancellationToken ct = default);

    /// <summary>
    /// Send an image message
    /// </summary>
    Task<SendMessageResponse?> SendImageAsync(
        string phoneNumberId,
        string accessToken,
        string to,
        string imageUrl,
        string? caption = null,
        CancellationToken ct = default);

    /// <summary>
    /// Send a document message
    /// </summary>
    Task<SendMessageResponse?> SendDocumentAsync(
        string phoneNumberId,
        string accessToken,
        string to,
        string documentUrl,
        string? filename = null,
        string? caption = null,
        CancellationToken ct = default);

    /// <summary>
    /// Mark a message as read
    /// </summary>
    Task<bool> MarkMessageAsReadAsync(
        string phoneNumberId,
        string accessToken,
        string messageId,
        CancellationToken ct = default);

    /// <summary>
    /// Get media URL for downloading
    /// </summary>
    Task<MediaUrlResponse?> GetMediaUrlAsync(
        string accessToken,
        string mediaId,
        CancellationToken ct = default);

    /// <summary>
    /// Download media content
    /// </summary>
    Task<byte[]?> DownloadMediaAsync(
        string accessToken,
        string mediaUrl,
        CancellationToken ct = default);
}

public class WhatsAppApiClient : IWhatsAppApiClient
{
    private readonly HttpClient _httpClient;
    private readonly WhatsAppApiSettings _settings;
    private readonly ILogger<WhatsAppApiClient> _logger;
    private readonly JsonSerializerOptions _jsonOptions;

    public WhatsAppApiClient(
        HttpClient httpClient,
        IOptions<WhatsAppApiSettings> settings,
        ILogger<WhatsAppApiClient> logger)
    {
        _httpClient = httpClient;
        _settings = settings.Value;
        _logger = logger;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
            DefaultIgnoreCondition = System.Text.Json.Serialization.JsonIgnoreCondition.WhenWritingNull
        };
    }

    public async Task<SendMessageResponse?> SendTextMessageAsync(
        string phoneNumberId,
        string accessToken,
        string to,
        string text,
        string? replyToMessageId = null,
        CancellationToken ct = default)
    {
        var request = new SendMessageRequest
        {
            To = to,
            Type = "text",
            Text = new TextMessage { Body = text }
        };

        if (!string.IsNullOrEmpty(replyToMessageId))
        {
            request.Context = new ReplyContext { MessageId = replyToMessageId };
        }

        return await SendMessageAsync(phoneNumberId, accessToken, request, ct);
    }

    public async Task<SendMessageResponse?> SendInteractiveButtonsAsync(
        string phoneNumberId,
        string accessToken,
        string to,
        string bodyText,
        List<(string id, string title)> buttons,
        string? headerText = null,
        string? footerText = null,
        CancellationToken ct = default)
    {
        if (buttons.Count > 3)
        {
            _logger.LogWarning("WhatsApp interactive buttons limited to 3, truncating from {Count}", buttons.Count);
            buttons = buttons.Take(3).ToList();
        }

        var request = new SendMessageRequest
        {
            To = to,
            Type = "interactive",
            Interactive = new InteractiveMessage
            {
                Type = "button",
                Header = !string.IsNullOrEmpty(headerText) ? new InteractiveHeader { Text = headerText } : null,
                Body = new InteractiveBody { Text = bodyText },
                Footer = !string.IsNullOrEmpty(footerText) ? new InteractiveFooter { Text = footerText } : null,
                Action = new InteractiveAction
                {
                    Buttons = buttons.Select(b => new InteractiveButton
                    {
                        Type = "reply",
                        Reply = new InteractiveButtonReply
                        {
                            Id = b.id,
                            Title = TruncateButtonTitle(b.title)
                        }
                    }).ToList()
                }
            }
        };

        return await SendMessageAsync(phoneNumberId, accessToken, request, ct);
    }

    public async Task<SendMessageResponse?> SendInteractiveListAsync(
        string phoneNumberId,
        string accessToken,
        string to,
        string bodyText,
        string buttonText,
        List<InteractiveSection> sections,
        string? headerText = null,
        string? footerText = null,
        CancellationToken ct = default)
    {
        var request = new SendMessageRequest
        {
            To = to,
            Type = "interactive",
            Interactive = new InteractiveMessage
            {
                Type = "list",
                Header = !string.IsNullOrEmpty(headerText) ? new InteractiveHeader { Text = headerText } : null,
                Body = new InteractiveBody { Text = bodyText },
                Footer = !string.IsNullOrEmpty(footerText) ? new InteractiveFooter { Text = footerText } : null,
                Action = new InteractiveAction
                {
                    Button = TruncateListButton(buttonText),
                    Sections = sections
                }
            }
        };

        return await SendMessageAsync(phoneNumberId, accessToken, request, ct);
    }

    public async Task<SendMessageResponse?> SendTemplateMessageAsync(
        string phoneNumberId,
        string accessToken,
        string to,
        string templateName,
        string languageCode,
        List<string>? bodyParameters = null,
        CancellationToken ct = default)
    {
        var request = new SendMessageRequest
        {
            To = to,
            Type = "template",
            Template = new TemplateMessage
            {
                Name = templateName,
                Language = new TemplateLanguage { Code = languageCode }
            }
        };

        if (bodyParameters?.Count > 0)
        {
            request.Template.Components =
            [
                new TemplateComponent
                {
                    Type = "body",
                    Parameters = bodyParameters.Select(p => new TemplateParameter
                    {
                        Type = "text",
                        Text = p
                    }).ToList()
                }
            ];
        }

        return await SendMessageAsync(phoneNumberId, accessToken, request, ct);
    }

    public async Task<SendMessageResponse?> SendImageAsync(
        string phoneNumberId,
        string accessToken,
        string to,
        string imageUrl,
        string? caption = null,
        CancellationToken ct = default)
    {
        var request = new SendMessageRequest
        {
            To = to,
            Type = "image",
            Image = new OutgoingMediaMessage
            {
                Link = imageUrl,
                Caption = caption
            }
        };

        return await SendMessageAsync(phoneNumberId, accessToken, request, ct);
    }

    public async Task<SendMessageResponse?> SendDocumentAsync(
        string phoneNumberId,
        string accessToken,
        string to,
        string documentUrl,
        string? filename = null,
        string? caption = null,
        CancellationToken ct = default)
    {
        var request = new SendMessageRequest
        {
            To = to,
            Type = "document",
            Document = new OutgoingDocumentMessage
            {
                Link = documentUrl,
                Filename = filename,
                Caption = caption
            }
        };

        return await SendMessageAsync(phoneNumberId, accessToken, request, ct);
    }

    public async Task<bool> MarkMessageAsReadAsync(
        string phoneNumberId,
        string accessToken,
        string messageId,
        CancellationToken ct = default)
    {
        try
        {
            var url = $"{_settings.GraphApiBaseUrl}/{_settings.GraphApiVersion}/{phoneNumberId}/messages";

            using var request = new HttpRequestMessage(HttpMethod.Post, url);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            var payload = new
            {
                messaging_product = "whatsapp",
                status = "read",
                message_id = messageId
            };

            request.Content = new StringContent(
                JsonSerializer.Serialize(payload, _jsonOptions),
                Encoding.UTF8,
                "application/json");

            var response = await _httpClient.SendAsync(request, ct);
            return response.IsSuccessStatusCode;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to mark message {MessageId} as read", messageId);
            return false;
        }
    }

    public async Task<MediaUrlResponse?> GetMediaUrlAsync(
        string accessToken,
        string mediaId,
        CancellationToken ct = default)
    {
        try
        {
            var url = $"{_settings.GraphApiBaseUrl}/{_settings.GraphApiVersion}/{mediaId}";

            using var request = new HttpRequestMessage(HttpMethod.Get, url);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            var response = await _httpClient.SendAsync(request, ct);

            if (!response.IsSuccessStatusCode)
            {
                var errorContent = await response.Content.ReadAsStringAsync(ct);
                _logger.LogError("Failed to get media URL for {MediaId}: {Error}", mediaId, errorContent);
                return null;
            }

            var content = await response.Content.ReadAsStringAsync(ct);
            return JsonSerializer.Deserialize<MediaUrlResponse>(content, _jsonOptions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get media URL for {MediaId}", mediaId);
            return null;
        }
    }

    public async Task<byte[]?> DownloadMediaAsync(
        string accessToken,
        string mediaUrl,
        CancellationToken ct = default)
    {
        try
        {
            using var request = new HttpRequestMessage(HttpMethod.Get, mediaUrl);
            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            var response = await _httpClient.SendAsync(request, ct);

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Failed to download media from {Url}: {Status}", mediaUrl, response.StatusCode);
                return null;
            }

            return await response.Content.ReadAsByteArrayAsync(ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to download media from {Url}", mediaUrl);
            return null;
        }
    }

    private async Task<SendMessageResponse?> SendMessageAsync(
        string phoneNumberId,
        string accessToken,
        SendMessageRequest request,
        CancellationToken ct)
    {
        try
        {
            var url = $"{_settings.GraphApiBaseUrl}/{_settings.GraphApiVersion}/{phoneNumberId}/messages";

            using var httpRequest = new HttpRequestMessage(HttpMethod.Post, url);
            httpRequest.Headers.Authorization = new AuthenticationHeaderValue("Bearer", accessToken);

            var json = JsonSerializer.Serialize(request, _jsonOptions);
            _logger.LogDebug("Sending WhatsApp message: {Json}", json);

            httpRequest.Content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _httpClient.SendAsync(httpRequest, ct);
            var content = await response.Content.ReadAsStringAsync(ct);

            if (!response.IsSuccessStatusCode)
            {
                var error = JsonSerializer.Deserialize<WhatsAppErrorResponse>(content, _jsonOptions);
                _logger.LogError("WhatsApp API error: {Code} - {Message}",
                    error?.Error?.Code, error?.Error?.Message);
                return null;
            }

            return JsonSerializer.Deserialize<SendMessageResponse>(content, _jsonOptions);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send WhatsApp message to {To}", request.To);
            return null;
        }
    }

    /// <summary>
    /// WhatsApp button titles are limited to 20 characters
    /// </summary>
    private static string TruncateButtonTitle(string title)
    {
        return title.Length > 20 ? title[..17] + "..." : title;
    }

    /// <summary>
    /// WhatsApp list button text is limited to 20 characters
    /// </summary>
    private static string TruncateListButton(string text)
    {
        return text.Length > 20 ? text[..17] + "..." : text;
    }
}

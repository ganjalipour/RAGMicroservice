using Grpc.Core;
using VatanAI.Shared.Common.Integrations;
using VatanAI.Shared.Grpc.Core;
using VatanAI.Shared.Grpc.Integrations.Email;

namespace VatanAI.Integration.Email.Services;

/// <summary>
/// gRPC service for sending emails.
/// Uses IEmailSender abstraction - actual provider is injected via DI.
/// Supports per-business config with platform-level fallback.
/// </summary>
public class EmailGrpcService : EmailService.EmailServiceBase
{
    private readonly IEmailSender _emailSender;
    private readonly IntegrationInstance.IntegrationInstanceClient _integrationClient;
    private readonly IConfiguration _configuration;
    private readonly ILogger<EmailGrpcService> _logger;

    public EmailGrpcService(
        IEmailSender emailSender,
        IntegrationInstance.IntegrationInstanceClient integrationClient,
        IConfiguration configuration,
        ILogger<EmailGrpcService> logger)
    {
        _emailSender = emailSender;
        _integrationClient = integrationClient;
        _configuration = configuration;
        _logger = logger;
    }

    /// <summary>
    /// Send a single email using provided credentials.
    /// </summary>
    public override async Task<SendEmailResponse> SendEmail(
        Shared.Grpc.Integrations.Email.SendEmailRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation("SendEmail request received for {ToEmail}", request.ToEmail);

        var message = new EmailMessage
        {
            Credentials = request.FromEmail, // TODO: Pass credentials properly via metadata or config
            ToEmail = request.ToEmail,
            ToName = request.ToName,
            FromEmail = request.FromEmail,
            FromName = request.FromName,
            ReplyToEmail = request.ReplyTo,
            Subject = request.Subject,
            BodyHtml = request.BodyHtml,
            BodyText = request.BodyText,
            TemplateId = request.TemplateId,
            TemplateData = request.TemplateData?.ToDictionary(x => x.Key, x => x.Value)
        };

        var result = await _emailSender.SendAsync(message, context.CancellationToken);

        return new SendEmailResponse
        {
            Success = result.Success,
            MessageId = result.MessageId ?? "",
            ErrorMessage = result.ErrorMessage ?? ""
        };
    }

    /// <summary>
    /// Send notification email to business owner using business's Email integration config.
    /// Falls back to platform config if business doesn't have their own.
    /// </summary>
    public override async Task<SendEmailResponse> SendBusinessNotification(
        BusinessNotificationRequest request,
        ServerCallContext context)
    {
        _logger.LogInformation(
            "SendBusinessNotification request: BusinessId={BusinessId}, Type={Type}",
            request.BusinessId, request.NotificationType);

        try
        {
            // Get Email integration config for the business (or fallback)
            var emailConfig = await GetEmailConfigWithFallbackAsync(request.BusinessId, context.CancellationToken);
            if (emailConfig == null)
            {
                _logger.LogWarning("Email integration not configured for business {BusinessId} and no fallback available", request.BusinessId);
                return new SendEmailResponse
                {
                    Success = false,
                    ErrorMessage = "Email integration not configured for this business"
                };
            }

            // Validate required config
            if (string.IsNullOrEmpty(emailConfig.ApiKey) || string.IsNullOrEmpty(emailConfig.SenderEmail))
            {
                _logger.LogWarning("Email integration missing required config for business {BusinessId}", request.BusinessId);
                return new SendEmailResponse
                {
                    Success = false,
                    ErrorMessage = "Email integration missing API key or sender email"
                };
            }

            // Get business email (recipient)
            var businessEmail = await GetBusinessEmailAsync(request.BusinessId, context.CancellationToken);
            if (string.IsNullOrEmpty(businessEmail))
            {
                _logger.LogWarning("Business email not found for business {BusinessId}", request.BusinessId);
                return new SendEmailResponse
                {
                    Success = false,
                    ErrorMessage = "Business email not configured"
                };
            }

            // Determine template ID if configured
            var templateId = emailConfig.TemplateIds?.GetValueOrDefault(request.NotificationType);

            var message = new EmailMessage
            {
                Credentials = emailConfig.ApiKey,
                ToEmail = businessEmail,
                FromEmail = emailConfig.SenderEmail,
                FromName = emailConfig.SenderName,
                ReplyToEmail = emailConfig.ReplyToEmail,
                Subject = request.Subject,
                BodyHtml = emailConfig.UseHtml ? request.BodyHtml : null,
                BodyText = request.BodyText,
                TemplateId = templateId,
                TemplateData = request.Metadata?.ToDictionary(x => x.Key, x => x.Value)
            };

            var result = await _emailSender.SendAsync(message, context.CancellationToken);

            return new SendEmailResponse
            {
                Success = result.Success,
                MessageId = result.MessageId ?? "",
                ErrorMessage = result.ErrorMessage ?? ""
            };
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send business notification for business {BusinessId}", request.BusinessId);
            return new SendEmailResponse
            {
                Success = false,
                ErrorMessage = ex.Message
            };
        }
    }

    /// <summary>
    /// Get email config for business, falling back to platform config if not available.
    /// </summary>
    private async Task<EmailIntegrationConfig?> GetEmailConfigWithFallbackAsync(int businessId, CancellationToken ct)
    {
        // Try to get business-specific config first
        var businessConfig = await GetEmailConfigAsync(businessId, ct);
        if (businessConfig != null && !string.IsNullOrEmpty(businessConfig.ApiKey))
        {
            _logger.LogDebug("Using business-specific email config for business {BusinessId}", businessId);
            return businessConfig;
        }

        // Fall back to platform config
        var fallbackEnabled = _configuration.GetValue<bool>("Email:FallbackEnabled");
        if (!fallbackEnabled)
        {
            _logger.LogDebug("Fallback email config disabled");
            return null;
        }

        var fallbackApiKey = _configuration["Email:FallbackApiKey"];
        var fallbackSenderEmail = _configuration["Email:FallbackSenderEmail"];

        if (string.IsNullOrEmpty(fallbackApiKey) || string.IsNullOrEmpty(fallbackSenderEmail))
        {
            _logger.LogDebug("Fallback email config incomplete");
            return null;
        }

        _logger.LogInformation("Using platform fallback email config for business {BusinessId}", businessId);
        return new EmailIntegrationConfig
        {
            ApiKey = fallbackApiKey,
            SenderEmail = fallbackSenderEmail,
            SenderName = _configuration["Email:FallbackSenderName"] ?? "VatanAI",
            UseHtml = true
        };
    }

    private async Task<EmailIntegrationConfig?> GetEmailConfigAsync(int businessId, CancellationToken ct)
    {
        try
        {
            var response = await _integrationClient.GetInstanceAsync(new GetInstanceRequest
            {
                BusinessId = businessId.ToString(),
                IntegrationKey = "Email"
            }, cancellationToken: ct);

            if (string.IsNullOrEmpty(response.Configuration))
                return null;

            return IntegrationConfigBase.Deserialize<EmailIntegrationConfig>(response.Configuration);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get Email config for business {BusinessId}", businessId);
            return null;
        }
    }

    private async Task<string?> GetBusinessEmailAsync(int businessId, CancellationToken ct)
    {
        try
        {
            // Get business info from Core service
            var response = await _integrationClient.GetBusinessInfoAsync(new GetBusinessInfoRequest
            {
                BusinessId = businessId
            }, cancellationToken: ct);

            if (response.Found && !string.IsNullOrEmpty(response.Email))
            {
                return response.Email;
            }

            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get business email for business {BusinessId}", businessId);
            return null;
        }
    }
}

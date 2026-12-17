namespace VatanAI.Integration.Email.Services;

/// <summary>
/// Generic interface for sending emails.
/// Implementations can use any email provider (SendGrid, SMTP, Mailgun, SES, etc.)
/// </summary>
public interface IEmailSender
{
    /// <summary>
    /// Send an email using the configured provider.
    /// </summary>
    Task<EmailSendResult> SendAsync(EmailMessage message, CancellationToken ct = default);
}

/// <summary>
/// Generic email message model - provider agnostic.
/// </summary>
public class EmailMessage
{
    /// <summary>
    /// Provider credentials (API key, connection string, etc.)
    /// Format depends on the provider implementation.
    /// </summary>
    public required string Credentials { get; set; }

    /// <summary>
    /// Recipient email address.
    /// </summary>
    public required string ToEmail { get; set; }

    /// <summary>
    /// Recipient display name (optional).
    /// </summary>
    public string? ToName { get; set; }

    /// <summary>
    /// Sender email address.
    /// </summary>
    public required string FromEmail { get; set; }

    /// <summary>
    /// Sender display name (optional).
    /// </summary>
    public string? FromName { get; set; }

    /// <summary>
    /// Reply-to email address (optional).
    /// </summary>
    public string? ReplyToEmail { get; set; }

    /// <summary>
    /// Email subject line.
    /// </summary>
    public required string Subject { get; set; }

    /// <summary>
    /// HTML body content (optional).
    /// </summary>
    public string? BodyHtml { get; set; }

    /// <summary>
    /// Plain text body content (optional).
    /// </summary>
    public string? BodyText { get; set; }

    /// <summary>
    /// Template identifier for provider-specific templates (optional).
    /// </summary>
    public string? TemplateId { get; set; }

    /// <summary>
    /// Template variables for dynamic content (optional).
    /// </summary>
    public Dictionary<string, string>? TemplateData { get; set; }
}

/// <summary>
/// Generic result model for email sending - provider agnostic.
/// </summary>
public class EmailSendResult
{
    /// <summary>
    /// Whether the email was sent successfully.
    /// </summary>
    public bool Success { get; set; }

    /// <summary>
    /// Provider's message ID for tracking (optional).
    /// </summary>
    public string? MessageId { get; set; }

    /// <summary>
    /// Error message if sending failed (optional).
    /// </summary>
    public string? ErrorMessage { get; set; }

    /// <summary>
    /// HTTP status code from the provider (optional).
    /// </summary>
    public int? StatusCode { get; set; }

    /// <summary>
    /// Create a success result.
    /// </summary>
    public static EmailSendResult Ok(string? messageId = null, int? statusCode = null) => new()
    {
        Success = true,
        MessageId = messageId,
        StatusCode = statusCode
    };

    /// <summary>
    /// Create a failure result.
    /// </summary>
    public static EmailSendResult Fail(string errorMessage, int? statusCode = null) => new()
    {
        Success = false,
        ErrorMessage = errorMessage,
        StatusCode = statusCode
    };
}

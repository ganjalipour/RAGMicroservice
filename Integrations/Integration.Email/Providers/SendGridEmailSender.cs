using SendGrid;
using SendGrid.Helpers.Mail;
using VatanAI.Integration.Email.Services;

namespace VatanAI.Integration.Email.Providers;

/// <summary>
/// SendGrid implementation of IEmailSender.
/// Uses SendGrid API to send emails.
/// </summary>
public class SendGridEmailSender : IEmailSender
{
    private readonly ILogger<SendGridEmailSender> _logger;

    public SendGridEmailSender(ILogger<SendGridEmailSender> logger)
    {
        _logger = logger;
    }

    public async Task<EmailSendResult> SendAsync(EmailMessage message, CancellationToken ct = default)
    {
        if (string.IsNullOrEmpty(message.Credentials))
        {
            _logger.LogWarning("SendGrid API key is missing");
            return EmailSendResult.Fail("API key is required");
        }

        try
        {
            var client = new SendGridClient(message.Credentials);
            var from = new EmailAddress(message.FromEmail, message.FromName);
            var to = new EmailAddress(message.ToEmail, message.ToName);

            SendGridMessage msg;

            // Use template if provided
            if (!string.IsNullOrEmpty(message.TemplateId))
            {
                msg = new SendGridMessage
                {
                    From = from,
                    Subject = message.Subject,
                    TemplateId = message.TemplateId
                };
                msg.AddTo(to);

                // Add dynamic template data
                if (message.TemplateData?.Count > 0)
                {
                    var templateDataObj = message.TemplateData.ToDictionary(
                        kvp => kvp.Key,
                        kvp => (object)kvp.Value
                    );
                    msg.SetTemplateData(templateDataObj);
                }
            }
            else
            {
                // Create message with plain text and/or HTML content
                msg = MailHelper.CreateSingleEmail(
                    from,
                    to,
                    message.Subject,
                    message.BodyText,
                    message.BodyHtml);
            }

            // Set reply-to if provided
            if (!string.IsNullOrEmpty(message.ReplyToEmail))
            {
                msg.ReplyTo = new EmailAddress(message.ReplyToEmail);
            }

            var response = await client.SendEmailAsync(msg, ct);

            var success = response.StatusCode == System.Net.HttpStatusCode.OK ||
                          response.StatusCode == System.Net.HttpStatusCode.Accepted ||
                          response.StatusCode == System.Net.HttpStatusCode.Created;

            if (!success)
            {
                var body = await response.Body.ReadAsStringAsync(ct);
                _logger.LogError("SendGrid API error: {StatusCode} - {Body}",
                    response.StatusCode, body);

                return EmailSendResult.Fail($"Provider error: {body}", (int)response.StatusCode);
            }

            // Extract message ID from headers
            var messageId = response.Headers?.TryGetValues("X-Message-Id", out var values) == true
                ? values.FirstOrDefault()
                : null;

            _logger.LogInformation("Email sent successfully to {ToEmail}, MessageId: {MessageId}",
                message.ToEmail, messageId);

            return EmailSendResult.Ok(messageId, (int)response.StatusCode);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to send email to {ToEmail}", message.ToEmail);
            return EmailSendResult.Fail(ex.Message);
        }
    }
}

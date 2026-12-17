using MailKit.Net.Smtp;
using MimeKit;
namespace VatanAI.Core.Common.Network.Email;

public class MailKitEmailSender : IEmailSender
{
    public string SmtpHost { get; }
    public int SmtpPort { get; }
    public string SmtpUsername { get; }
    public string SmtpPassword { get; }
    public bool EnableTls { get; }

    public MailKitEmailSender(string smtpHost, int smtpPort, string smtpUsername, string smtpPassword, bool enableTls = true)
    {
        SmtpHost = smtpHost;
        SmtpPort = smtpPort;
        SmtpUsername = smtpUsername;
        SmtpPassword = smtpPassword;
        EnableTls = enableTls;
    }

    public async Task SendAsync(string subject, string body, string from, string to, string? fromDisplayName = null, string? toDisplayName = null, bool isBodyHtml = true)
    {
        MimeMessage message = new MimeMessage();
        message.From.Add(new MailboxAddress(fromDisplayName, from));
        message.To.Add(new MailboxAddress(toDisplayName, to));
        message.Subject = subject;


        BodyBuilder emailBodyBuilder = new BodyBuilder();
        if (isBodyHtml)
        {
            emailBodyBuilder.HtmlBody = body;
        }
        else
        {
            emailBodyBuilder.TextBody = body;
        }

        message.Body = emailBodyBuilder.ToMessageBody();

        using (SmtpClient client = new SmtpClient())
        {
            client.Connect(SmtpHost, SmtpPort, EnableTls);
            client.Authenticate(SmtpUsername, SmtpPassword);
            await client.SendAsync(message);
            client.Disconnect(true);
        }
    }
}

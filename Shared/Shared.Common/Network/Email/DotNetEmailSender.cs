using System.Net;
using System.Net.Mail;
namespace VatanAI.Core.Common.Network.Email;

public class DotNetEmailSender : IEmailSender
{
    public string SmtpHost { get; }
    public int SmtpPort { get; }
    public string SmtpUsername { get; }
    public string SmtpPassword { get; }
    public bool EnableSsl { get; }

    public DotNetEmailSender(string smtpHost, int smtpPort, string smtpUsername, string smtpPassword, bool enableSsl = true)
    {
        SmtpHost = smtpHost;
        SmtpPort = smtpPort;
        SmtpUsername = smtpUsername;
        SmtpPassword = smtpPassword;
        EnableSsl = enableSsl;
    }

    public async Task SendAsync(string subject, string body, string from, string to, string? fromDisplayName = null, string? toDisplayName = null, bool isBodyHtml = true)
    {
        using (var smtp = new SmtpClient
        {
            Host = SmtpHost,
            Port = SmtpPort,
            EnableSsl = EnableSsl,
            DeliveryMethod = SmtpDeliveryMethod.Network,
            UseDefaultCredentials = false,
            Credentials = new NetworkCredential(SmtpUsername, SmtpPassword),
        })
        {
            var fromAddress = new MailAddress(from, fromDisplayName);
            var toAddress = new MailAddress(to, toDisplayName);

            using (var message = new MailMessage(fromAddress, toAddress)
            {
                Subject = subject,
                Body = body,
                IsBodyHtml = isBodyHtml,
                SubjectEncoding = Encoding.UTF8,
                BodyEncoding = Encoding.UTF8,
            })
            {
                await smtp.SendMailAsync(message);
            }
        }
    }
}

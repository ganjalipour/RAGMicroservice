namespace VatanAI.Core.Common.Network.Email;

public interface IEmailSender
{
    Task SendAsync(string subject, string body, string from, string to, string? fromDisplayName = null, string? toDisplayName = null,
        bool isBodyHtml = true);
}

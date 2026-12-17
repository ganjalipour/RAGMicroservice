using System.Text;
using VatanAI.Integration.Bale.Common.Service;
using VatanAI.Shared.Events.Core;
using VatanAI.Shared.Events.Integrations.Bale;

namespace VatanAI.Integration.Bale.AdminBot.Consumers;

internal class BusinessCreatedEventConsumer(AdminBotChatService adminBotChatService, TelegramBotClient adminBot) :
    IConsumer<BusinessCreatedEvent>
{
    public async Task Consume(ConsumeContext<BusinessCreatedEvent> context)
    {
        var message = context.Message;

        var sb = new StringBuilder();
        sb.AppendLine("*یک کسب و کار ثبت نام کرد!*");
        sb.AppendLine();
        sb.AppendLine($"*شناسه کسب و کار:* {message.BusinessId}");
        sb.AppendLine();
        sb.AppendLine();
        sb.AppendLine($"مالک کسب و کار:");
        sb.AppendLine($"*نام:* {message.FirstName} {message.LastName}");
        sb.AppendLine($"*موبایل:* {message.MobileNumber}");
        
        // Send message to admins
        var adminBotChats = await adminBotChatService.GetAllChatsAsync();
        foreach (var chat in adminBotChats)
        {
            await adminBot.SendMessage(chat.ChatId, sb.ToString());
        }
    }
}

using System.Text;
using VatanAI.Integration.Bale.Common.Data;
using VatanAI.Integration.Bale.Common.Service;
using VatanAI.Shared.Events.Core;

namespace VatanAI.Integration.Bale.AdminBot.Consumers;

internal class BusinessSetupCompletedEventConsumer(AdminBotChatService adminBotChatService, TelegramBotClient adminBot) :
    IConsumer<BusinessSetupCompletedEvent>
{
    public async Task Consume(ConsumeContext<BusinessSetupCompletedEvent> context)
    {
        var message = context.Message;

        var sb = new StringBuilder();
        sb.AppendLine("*کسب و کار راه‌اندازی شد*");
        sb.AppendLine();
        sb.AppendLine($"*شناسه:* {message.Id}");
        sb.AppendLine($"*نام:* {message.Name}");
        sb.AppendLine($"*شرح:* {message.Headline}");
        
        // Send message to admins
        var adminBotChats = await adminBotChatService.GetAllChatsAsync();
        foreach (var chat in adminBotChats)
        {
            await adminBot.SendMessage(chat.ChatId, sb.ToString());
        }
    }
}

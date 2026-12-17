using System.Text;
using VatanAI.Integration.Bale.Common.Service;
using VatanAI.Shared.Events.Integrations.Bale;

namespace VatanAI.Integration.Bale.AdminBot.Consumers;

internal class UserStartedBalePlatformBotEventConsumer(AdminBotChatService adminBotChatService, TelegramBotClient adminBot) :
    IConsumer<UserStartedBalePlatformBotEvent>
{
    public async Task Consume(ConsumeContext<UserStartedBalePlatformBotEvent> context)
    {
        var message = context.Message;

        var sb = new StringBuilder();
        sb.AppendLine("*یک کاربر ربات سکو را استارت زد! *");
        sb.AppendLine();
        sb.AppendLine($"*نام:* {message.BaleUserFirstName} {message.BaleUserLastName}");
        sb.AppendLine($"*نام کاربری بله:* {message.BaleUserName}");
        sb.AppendLine($"*شناسه چت:* {message.ChatId}");

        // Send message to admins
        var adminBotChats = await adminBotChatService.GetAllChatsAsync();
        foreach (var chat in adminBotChats)
        {
            await adminBot.SendMessage(chat.ChatId, sb.ToString());
        }
    }
}

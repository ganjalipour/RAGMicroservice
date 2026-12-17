namespace VatanAI.Billing.Worker.EventConsumers;

using System.Text;
using Telegram.Bot;
using VatanAI.Integration.Bale.Common.Data;
using VatanAI.Shared.Events.Core;

internal class SubscriptionExpiredEventConsumer(BaleDbContext dbContext, TelegramBotClient platformBot) : IConsumer<SubscriptionExpiredEvent>
{
    public async Task Consume(ConsumeContext<SubscriptionExpiredEvent> context)
    {
        var message = context.Message;
        var businessOwnerChat = await dbContext.PlatformBotChats
            .SingleAsync(x => x.BusinessId == message.BusinessId);

        var sb = new StringBuilder();
        sb.AppendLine("کاربر گرامی، اعتبار اشتراک شما تمام شده است.");
        sb.AppendLine($"لطفا جهت تمدید اشتراک، از طریق پنل کاربری اقدام فرمایید.");

        // Send message to business owner
        await platformBot.SendMessage(businessOwnerChat.ChatId, sb.ToString());
    }
}
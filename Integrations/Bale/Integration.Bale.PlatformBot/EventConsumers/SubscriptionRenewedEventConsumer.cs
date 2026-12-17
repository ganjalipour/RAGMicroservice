namespace VatanAI.Billing.Worker.EventConsumers;

using Dot0.Common.Date;
using System.Text;
using Telegram.Bot;
using VatanAI.Integration.Bale.Common.Data;
using VatanAI.Shared.Events.Core;

internal class SubscriptionRenewedEventConsumer(BaleDbContext dbContext, TelegramBotClient platformBot) : IConsumer<SubscriptionRenewedEvent>
{
    public async Task Consume(ConsumeContext<SubscriptionRenewedEvent> context)
    {
        var message = context.Message;
        var businessOwnerChat = await dbContext.PlatformBotChats
            .SingleAsync(x => x.BusinessId == message.BusinessId);

        var sb = new StringBuilder();
        sb.AppendLine("خرید اشتراک با موفقیت انجام شد");
        sb.AppendLine($"بسته: پایه");
        sb.AppendLine($"تاریخ پایان: " + message.EndAt?.ToPersianDateString() ?? "-");

        // Send message to business owner
        await platformBot.SendMessage(businessOwnerChat.ChatId, sb.ToString());
    }
}
using Dot0.Common.Date;
using System.Text;
using Telegram.Bot;
using VatanAI.Integration.Bale.Common.Data;
using VatanAI.Shared.Events.Core;
namespace VatanAI.Billing.Worker.EventConsumers;


internal class SubscriptionLowCreditEventConsumer(BaleDbContext dbContext, TelegramBotClient platformBot) : IConsumer<SubscriptionLowCreditEvent>
{
    public async Task Consume(ConsumeContext<SubscriptionLowCreditEvent> context)
    {
        var message = context.Message;
        var businessOwnerChat = await dbContext.PlatformBotChats
            .SingleAsync(x => x.BusinessId == message.BusinessId);

        var sb = new StringBuilder();
        sb.AppendLine("کاربر گرامی، 80 درصد از اعتبار اشتراک شما مصرف  شده است.");
        sb.AppendLine($"لطفا جهت تمدید اشتراک، از طریق پنل کاربری اقدام فرمایید.");


        // Send message to business owner
        await platformBot.SendMessage(businessOwnerChat.ChatId, sb.ToString());
    }
}
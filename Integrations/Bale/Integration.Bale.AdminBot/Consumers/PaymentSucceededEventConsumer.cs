namespace  VatanAI.Integration.Bale.AdminBot.Consumers;

using Dot0.Common.Date;
using System.Text;
using VatanAI.Integration.Bale.Common.Service;
using VatanAI.Shared.Events.Payment;

internal class PaymentSucceededEventConsumer(AdminBotChatService adminBotChatService, TelegramBotClient adminBot) :
    IConsumer<PaymentSucceededEvent>
{
    public async Task Consume(ConsumeContext<PaymentSucceededEvent> context)
    {
        var message = context.Message;

        var sb = new StringBuilder();
        sb.AppendLine("*پرداخت موفق*");
        sb.AppendLine();
        sb.AppendLine($"کسب و کار: {message.BusinessId}");
        sb.AppendLine($"شناسه کسب و کار: {message.BusinessId}");
        sb.AppendLine($"مقدار: {message.Amount / 10} تومان");
        sb.AppendLine($"تاریخ: {message.Date.ToPersianDateString()}");
        sb.AppendLine($"کد رهگیری درگاه پرداخت: {message.IpgTrackingCode}");
        //sb.AppendLine($"شناسه صورت حساب : {message.InvoiceId}");

        // Send message to admins
        var adminBotChats = await adminBotChatService.GetAllChatsAsync();
        foreach (var chat in adminBotChats)
        {
            await adminBot.SendMessage(chat.ChatId, sb.ToString());
        }
    }
}
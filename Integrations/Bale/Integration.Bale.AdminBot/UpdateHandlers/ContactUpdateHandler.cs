using System.Text;
using Telegram.Bot.Types.ReplyMarkups;
using VatanAI.Integration.Bale.AdminBot.Common;
using VatanAI.Integration.Bale.Common.Data;
using VatanAI.Integration.Bale.Common.Entities;
using VatanAI.Integration.Bale.Common.Service;
namespace VatanAI.Integration.Bale.AdminBot.UpdateHandlers.Special;


[AutoRegister("UpdateHandler[Message.Contact]", ServiceInterface = typeof(UpdateHandler))]
public class ContactUpdateHandler(
    BaleDbContext db, 
    AdminBotUserList adminBotUserList,
    AdminBotChatService adminBotChatService,
    SignUpGrpcService.SignUpGrpcServiceClient signUpGrpcService)
    : AdminBotUpdateHandler
{
    public override async Task HandleAsync()
    {
        var sb = new StringBuilder();
        var contact = Context.Update.Message!.Contact!;
        var from = Context.Update.Message!.From!;

        // Check mobile number
        var adminBotUser = adminBotUserList.Find(contact.PhoneNumber);
        if (adminBotUser == null)
        {
            return; // user is not allowed to register.
        }

        var chat = await db.AdminBotChats.SingleOrDefaultAsync(x => x.BaleUserId == Context.MessageFromId);
        if (chat != null)
        {
            // User has already signed up, no actions is needed.
            sb.AppendLine("خوش آمدید");
            await Context.AdminBot.SendMessage(Context.ChatId!.Value, sb.ToString(), replyMarkup: new ReplyKeyboardRemove());
            return;
        }

        // Signup admin
        var response = await signUpGrpcService.SignUpAdminAsync(new()
        {
            BaleUserId = from.Id,
            MobileNumber = contact.PhoneNumber,
            FirstName = contact.FirstName,
            LastName = contact.LastName,
        });

        chat = new AdminBotChat(response.UserId)
        {
            BaleUserId = from.Id,
            ChatId = Context.ChatId!.Value,
            MobileNumber = contact.PhoneNumber,
            FirstName = contact.FirstName,
            UserName = from.Username,
        };

        db.AdminBotChats.Add(chat);
        adminBotChatService.AddAdminBotChatToCache(chat);
        await db.SaveChangesAsync();

        sb.AppendLine($"*{from.FirstName} عزیز*");
        sb.AppendLine("از این به بعد آمار و گزارش‌های پروژه در همین ربات برای شما ارسال خواهد شد.");
        await Context.AdminBot.SendMessage(Context.ChatId!.Value, sb.ToString(), replyMarkup: new ReplyKeyboardRemove());
    }
}

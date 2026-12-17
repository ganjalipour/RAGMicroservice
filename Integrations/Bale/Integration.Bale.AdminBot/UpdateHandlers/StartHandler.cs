namespace VatanAI.Integration.Bale.AdminBot.UpdateHandlers;

using System.Text;
using Telegram.Bot.Types.ReplyMarkups;
using VatanAI.Integration.Bale.Common.Data;

[AutoRegister("UpdateHandler[/start]", ServiceInterface = typeof(UpdateHandler))]
public class StartHandler(BaleDbContext db) : AdminBotUpdateHandler
{
    public override async Task HandleAsync()
    {
        var userId = Context.MessageFromId!.Value;
        var adminBotChat = await db.AdminBotChats.SingleOrDefaultAsync(x => x.BaleUserId == userId);

        var sb = new StringBuilder();
        if (adminBotChat != null)
        {
            // User already has sign up
            sb.AppendLine($"*{adminBotChat.FirstName} عزیز*");
            sb.AppendLine("خوش آمدید");
            await Context.AdminBot.SendMessage(Context.ChatId!.Value, sb.ToString(), replyMarkup: new ReplyKeyboardRemove());
            return;
        }
        
        sb.AppendLine($"خوش آمدید!");
        sb.AppendLine($"لطفا جهت ثبت نام یا ورود، دکمه ارسال شماره تلفن را بزنید.");
        KeyboardButton[] replyMarkup = [new("ارسال شماره تلفن", requestContact: true)];
        await Context.AdminBot.SendMessage(Context.ChatId!.Value, sb.ToString(), replyMarkup: replyMarkup);
    }
}

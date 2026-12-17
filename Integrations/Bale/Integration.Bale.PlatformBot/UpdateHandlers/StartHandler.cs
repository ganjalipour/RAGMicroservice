namespace VatanAI.Integration.Bale.PlatformBot.UpdateHandlers;

using Dot0.TelegramBot.UpdateProcessing;
using MassTransit.Transports;
using System.Text;
using Telegram.Bot;
using Telegram.Bot.Types.ReplyMarkups;
using VatanAI.Integration.Bale.Common.Data;
using VatanAI.Integration.Bale.PlatformBot.Common;
using VatanAI.Shared.Common.Telegram;
using VatanAI.Shared.Events.Integrations.Bale;

[AutoRegister("UpdateHandler[/start]", ServiceInterface = typeof(UpdateHandler))]
public class StartHandler(BaleDbContext dbContext, IPublishEndpoint publishEndpoint) : PlatformBotUpdateHandler
{
    public override async Task HandleAsync()
    {
        var sb = new StringBuilder();
        var userId = Context.MessageFromId!.Value;
        var chat = await dbContext.PlatformBotChats.SingleOrDefaultAsync(x => x.BaleUserId == userId);

        if (chat != null)
        {
            // User already has signed up
            sb.AppendLine("برای ورود به ناحیه کاربری، دکمه پنل مدیریت را ضربه بزنید");
            await Context.PlatformBot.SendMessage(Context.ChatId!.Value, sb.ToString(), replyMarkup: new ReplyKeyboardRemove());
            return;
        }


        sb.AppendLine($"لطفا جهت ثبت نام یا ورود، دکمه ارسال شماره تلفن را بزنید.");
        await Context.PlatformBot.SendMessage(
            Context.ChatId!.Value,
            sb.ToString(),
            replyMarkup: new KeyboardButton[][] {
                    [new("ارسال شماره تلفن", requestContact: true)]
            });


        // Publish event
        var from = Context.Update.Message!.From!;
        await publishEndpoint.Publish(new UserStartedBalePlatformBotEvent()
        {
            ChatId = Context.Update.GetChatId(),
            BaleUserName = from.Username,
            BaleUserFirstName = from.Username,
            BaleUserLastName = from.LastName,
        });
    }
}

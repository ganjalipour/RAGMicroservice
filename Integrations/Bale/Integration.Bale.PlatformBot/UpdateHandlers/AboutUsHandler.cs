using Telegram.Bot;
using VatanAI.Integration.Bale.PlatformBot.Common;

namespace VatanAI.Integration.Bale.PlatformBot.UpdateHandlers;

[AutoRegister("UpdateHandler[/aboutus]", ServiceInterface = typeof(UpdateHandler))]
public class AboutUsHandler : PlatformBotUpdateHandler
{
    public override async Task HandleAsync()
    {
        //await Context.PlatformBot.SendMessage(Context.ChatId!.Value, "Hi");
    }
}

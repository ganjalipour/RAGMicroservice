using VatanAI.Integration.Bale.PlatformBot.Common;
using VatanAI.Shared.Common.Telegram;

namespace VatanAI.Integration.Bale.PlatformBot.Controllers;

[ApiController]
[AllowAnonymous]
[Route("integrations/bale/platformbot/webhook")]
public class WebHookController
    (UpdateProcessor updateProcessor, TelegramBotClient platformBot, IConfiguration configuration) : ControllerBase
{
    [HttpPost("")]
    public async Task<ActionResult> Index(Update update, [FromQuery(Name = "st")] string urlSecurityToken)
    {
        HttpContext.Items["update"] = update;
        var realUrlSecurityToken = configuration["Bots:PlatformBot:UrlSecurityToken"];

        if (urlSecurityToken != realUrlSecurityToken)
        {
            // Invalid secret token
            // We should return 200 OK even if the secret token is invalid, to prevent Bale from retrying the same update multiple times.
            return Ok();
        }

        var updateHandler = (PlatformBotUpdateHandler)updateProcessor.GetUpdateHandler(update, out var command);
        updateHandler!.Context = new()
        {
            ChatId = update.GetChatId(),
            Command = command,
            MessageFromId = update.Message?.From?.Id,
            PlatformBot = platformBot,
            Update = update,
        };

        await updateHandler.HandleAsync();
        return Ok();
    }
}

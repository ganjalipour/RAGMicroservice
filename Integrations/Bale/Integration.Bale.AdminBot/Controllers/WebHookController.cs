using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VatanAI.Shared.Common.Telegram;

namespace VatanAI.Integration.Bale.AdminBot.Controllers;

[ApiController]
[AllowAnonymous]
[Route("integrations/bale/adminbot/webhook")]
public class WebHookController
    (UpdateProcessor updateProcessor, TelegramBotClient adminBot, IConfiguration configuration) : ControllerBase
{
    [HttpPost("")]
    public async Task<ActionResult> Index(Update update, [FromQuery(Name = "st")] string urlSecurityToken)
    {
        var realUrlSecurityToken = configuration["Bots:AdminBot:UrlSecurityToken"];

        if (urlSecurityToken != realUrlSecurityToken)
        {
            // Invalid secret token. We should return 200 OK even if the secret token is invalid, to prevent Bale from retrying the same update multiple times.
            return Ok();
        }

        HttpContext.Items["update"] = update;
        var updateHandler = (AdminBotUpdateHandler)updateProcessor.GetUpdateHandler(update, out var command);
        updateHandler.Context = new()
        {
            ChatId = update.GetChatId(),
            Command = command,
            MessageFromId = update.Message?.From?.Id,
            AdminBot = adminBot,
            Update = update,
        };

        await updateHandler.HandleAsync();
        return Ok();
    }
}

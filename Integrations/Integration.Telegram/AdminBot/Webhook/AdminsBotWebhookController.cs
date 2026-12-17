using Microsoft.AspNetCore.Mvc;
using Telegram.Bot.Types;
using VatanAI.Integration.Telegram.Models;

namespace VatanAI.Integration.Telegram.AdminBot.Webhook;

// We only expose public APIs as webhooks.
// Other controllers should reside in the "User" folder, because only an authenticated user can call them from UI.
// So all controllers outside of "User" folder should be defined as Webhooks.

[ApiController]
[Route("integrations/telegram/webhooks/admin")]
public class AdminsBotWebhookController(TelegramSettings settings, ILogger<AdminsBotWebhookController> logger) : ControllerBase
{
    [HttpPost("")]
    public IActionResult ProcessWebhook([FromBody] Update update)
    {
        // Validate that the message is from an authorized admin chat
        var chatId = update.Message?.Chat?.Id ?? update.CallbackQuery?.Message?.Chat?.Id;

        if (chatId == null || !settings.AdminNotifications.AdminGroupChatIds.Contains(chatId.Value))
        {
            logger.LogWarning("Ignored update from non-admin chat {ChatId}", chatId);
            return Forbid();
        }

        // TODO: Implement admin command handling
        logger.LogInformation("Received admin webhook from chat {ChatId}", chatId);

        return Ok();
    }
}


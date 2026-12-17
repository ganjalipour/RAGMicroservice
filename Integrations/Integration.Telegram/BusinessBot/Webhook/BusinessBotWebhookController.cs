using Microsoft.AspNetCore.Mvc;
using Telegram.Bot.Types;
using VatanAI.Integration.Telegram.Common;

namespace VatanAI.Integration.Telegram.BusinessBot.Webhook;

[ApiController]
[Route("integrations/telegram/webhooks/business")]
public class BusinessBotWebhookController(
    ITelegramBotService botService,
    ITelegramConfigService configService,
    ILogger<BusinessBotWebhookController> logger) : ControllerBase
{
    [HttpPost("{businessId:int}")]
    public async Task<IActionResult> Process(int businessId, [FromBody] Update update)
    {
        logger.LogInformation("Received webhook for business {BusinessId}, update type: {UpdateType}",
            businessId, update.Type);

        // Fetch the business's Telegram configuration from Core
        var config = await configService.GetConfigAsync(businessId);

        if (config == null)
        {
            logger.LogWarning("No Telegram configuration found for BusinessId={BusinessId}", businessId);
            // Still process the update with default settings for now
        }
        else
        {
            logger.LogInformation("Loaded Telegram config for BusinessId={BusinessId}: EnableAI={EnableAI}",
                businessId, config.EnableAI);
        }

        // Process the Telegram update (calls AI service for private messages)
        await botService.ProcessUpdateAsync(businessId, update);

        return Ok();
    }
}


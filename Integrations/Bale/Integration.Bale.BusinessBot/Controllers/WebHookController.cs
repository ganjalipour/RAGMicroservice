using Dot0.Common.ExceptionHandling;
using Dot0.TelegramBot.ClientFactory;
using VatanAI.Integration.Bale.Common.Data;
using VatanAI.Shared.Common.Telegram;
namespace Integration.Bale.BusinessBot.Controllers;

[ApiController]
[AllowAnonymous]
[Route("integrations/bale/businessbot/webhook")]
public class WebHookController(
    UpdateProcessor updateProcessor,
    BaleDataProtector baleDataProtector,
    ITelegramBotClientFactory telegramBotClientFactory,
    BaleDbContext db,
    ILogger<WebHookController> logger)
    : ControllerBase
{
    [HttpPost("")]
    public async Task<ActionResult> Index(Update update, [FromQuery(Name = "st")] string secret)
    {
        int businessId;
        string botToken;
        TelegramBotClient businessBot;
        var chatId = update.GetChatId();

        try
        {
            // If secret is invalid, decryption process throw an exception.
            (businessId, botToken) = baleDataProtector.DecryptBusinessSecretToken(secret);
            businessBot = telegramBotClientFactory.CreateBotClient(botToken);
        }
        catch (Exception ex)
        {
            logger.LogError(ex, ex.Message);
            // We should return 200 OK even if processing fails, to prevent Bale from retrying the same update multiple times.
            return Ok();
        }

        HttpContext.Items["update"] = update;
        HttpContext.Items["businessBot"] = businessBot;

        await EnsureBusinessBotIsActive(businessId, businessBot, chatId);

        var updateHandler = (BusinessBotUpdateHandler)updateProcessor.GetUpdateHandler(update, out var command);
        updateHandler.Context = new()
        {
            BusinessId = businessId,
            BusinessBot = businessBot,
            ChatId = chatId,
            Command = command,
            MessageFromId = update.Message?.From?.Id,
            Update = update,
        };

        await updateHandler.HandleAsync();
        return Ok();
    }

    private async Task EnsureBusinessBotIsActive(int businessId, TelegramBotClient businessBot, long? chatId)
    {
        //TODO: We should retrive this data from the cache in the future!

        var businessConfiguration = await db.BusinessConfigurations.SingleAsync(x => x.BusinessId == businessId);
        if (!businessConfiguration.IsStarted)
        {
            throw new BusinessException("در حال حاضر ربات غیر فعال است و امکان پردازش دستور شما وجود ندارد.");
        }
    }
}
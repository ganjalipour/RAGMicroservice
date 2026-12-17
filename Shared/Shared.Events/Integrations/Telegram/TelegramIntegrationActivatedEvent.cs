namespace VatanAI.Shared.Events.Integrations.Telegram;

public class TelegramIntegrationActivatedEvent()
{
    public string TelegramBotApiKey { get; set; }
    public int BusinessId { get; set; }
    public int UserId { get; set; }
}

namespace VatanAI.Integration.Bale.Common.App;

public class PlatformBotUpdateHandlerContext
{
    public TelegramBotClient PlatformBot { get; set; }
    public Update Update { get; set; }
    public Command? Command { get; set; }
    public long? ChatId { get; set; }

    /// <summary>
    /// Update.Message?.From?.Id
    /// </summary>
    public long? MessageFromId { get; set; }
}

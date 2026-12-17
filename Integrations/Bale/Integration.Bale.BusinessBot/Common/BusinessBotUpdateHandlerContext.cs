using Dot0.TelegramBot;
namespace VatanAI.Integration.Bale.Common.App;

public class BusinessBotUpdateHandlerContext
{
    public TelegramBotClient BusinessBot { get; set; }
    public int BusinessId { get; set; }
    public Update Update { get; set; }
    public Command? Command { get; set; }
    public long? ChatId { get; set; }

    /// <summary>
    /// Update.Message?.From?.Id
    /// </summary>
    public long? MessageFromId { get; set; }
}

using Dot0.TelegramBot;
namespace VatanAI.Integration.Bale.Common.App;

public class AdminBotUpdateHandlerContext
{
    public TelegramBotClient AdminBot { get; set; }
    //public int AdminId { get; set; }
    public Update Update { get; set; }
    public Command? Command { get; set; }
    public long? ChatId { get; set; }

    /// <summary>
    /// Update.Message?.From?.Id
    /// </summary>
    public long? MessageFromId { get; set; }
}

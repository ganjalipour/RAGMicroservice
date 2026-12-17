using Dot0.TelegramBot.UpdateProcessing;
namespace VatanAI.Integration.Bale.Common.App;

/// <summary>
/// BusinessBotUpdateHandler
/// </summary>
public class BusinessBotUpdateHandler : UpdateHandler
{
    public new BusinessBotUpdateHandlerContext Context { set; get; }
}

namespace VatanAI.Integration.Bale.Common.Entities;

/// <summary>
/// Bale integration configurations for each business
/// </summary>
public class BusinessConfiguration : AppEntity
{
    public int BusinessId { get; set; }
    public string BotToken { get; set; }
    public bool IsStarted { get; set; }
    public DateTime? BotStatusChangedAt { get; set; }

    /// <summary>
    /// The message that will be sent to the customer when they start a conversation with the Business bot.
    /// </summary>
    public string? CustomerWelcomeMessage { get; set; }
    public int BotVisits { get; set; }

    public BusinessConfiguration()
    {
    }

    public BusinessConfiguration(int businessId, string businessBotToken, bool isStarted) : this()
    {
        BusinessId = businessId;
        BotToken = businessBotToken;
        IsStarted = isStarted;
    }

    public void EnsureBusinessBotTokenIsValid()
    {
        if (string.IsNullOrEmpty(BotToken))
        {
            throw new ArgumentNullException("BusinessBotToken");
        }
    }
}


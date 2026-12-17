namespace VatanAI.Shared.Events.Core;

/// <summary>
/// Subscription low remained credit event
/// </summary>
public class SubscriptionLowCreditEvent
{
    public int BusinessId { get; set; }
    public decimal RemainedTokens { get; set; }

    public SubscriptionLowCreditEvent(int businessId, decimal remainedTokens)
    {
        BusinessId = businessId;
        RemainedTokens = remainedTokens;
    }
}

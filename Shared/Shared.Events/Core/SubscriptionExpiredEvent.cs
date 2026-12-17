namespace VatanAI.Shared.Events.Core;

public class SubscriptionExpiredEvent
{
    public int BusinessId { get; set; }

    public SubscriptionExpiredEvent(int businessId)
    {
        BusinessId = businessId;
    }
}

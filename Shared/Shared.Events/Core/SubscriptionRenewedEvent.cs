using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;

namespace VatanAI.Shared.Events.Core;

/// <summary>
/// Event that is published when a subscription is renewed (either manually or automatically)
/// </summary>
public record SubscriptionRenewedEvent
{
    public int BusinessId { get; init; }
    public PlanKey PlanKey { get; init; }
    public DateTime? EndAt { get; init; }

    public SubscriptionRenewedEvent(int businessId, PlanKey planKey, DateTime? endAt)
    {
        BusinessId = businessId;
        PlanKey = planKey;
        EndAt = endAt;
    }
}

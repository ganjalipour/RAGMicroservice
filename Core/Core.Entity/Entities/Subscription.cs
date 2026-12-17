using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;

namespace VatanAI.Core.Entity.Entities;

/// <summary>
/// A subscription to a plan for a business.
/// </summary>
public class Subscription : AppEntity
{
    public int BusinessId { get; set; }
    public int PlanId { get; set; }

    // For performance reasons, we added Plan key here (redundency)
    public PlanKey PlanKey { get; set; }

    /// <summary>
    /// The first time that the subscription is created
    /// </summary>
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Current period end date
    /// Free subscriptions have no end date, so this field is nullable
    /// </summary>
    public DateTime? EndAt { get; set; }

    /// <summary>
    /// Subscription total tokens for the current period
    /// </summary>
    public decimal Tokens { get; set; }

    /// <summary>
    /// Used tokens of the current period
    /// </summary>
    public decimal UsedTokens { get; set; }

    public int ObjectStorageItemsQuota { get; set; }
    public long ObjectStorageBytesQuota { get; set; }
    public int ObjectStorageItems { get; set; }
    public long ObjectStorageBytes { get; set; }


    #region Computed Properties
    /// <summary>
    /// Remained tokens for the current period (Readonly)
    /// It can be negative if the user has used more tokens than the subscription allows.
    /// </summary>
    public decimal RemainedTokens => Tokens - UsedTokens;
    public decimal RemainedPercentage => Tokens > 0 ? (RemainedTokens / Tokens) * 100 : 0;
    public decimal Credits => Math.Ceiling(Tokens / 1000);
    public decimal UsedCredits => Math.Ceiling(UsedTokens / 1000);
    public decimal RemainedCredits => Math.Ceiling(RemainedTokens / 1000);
    #endregion


    #region Feature Availablity Flags (Computed Properties)
    public bool IsAiFeatureAvailable => PlanKey != PlanKey.Free && RemainedTokens > 0;
    public bool IsCommerceFeatureAvailable => PlanKey != PlanKey.Free && RemainedTokens > 0;
    public bool IsBookingFeatureAvailable => PlanKey != PlanKey.Free && RemainedTokens > 0;
    #endregion


    #region Navigation Properties
    public Plan Plan { get; set; }
    public Business Business { get; set; }
    #endregion

    public Subscription()
    {
    }

    /// <summary>
    /// Creates a 1 month plan
    /// </summary>
    public Subscription(Plan plan, DateTime? endAt)
    {
        Plan = plan;
        CreatedAt = DateTime.UtcNow;
        EndAt = endAt;
        UsedTokens = 0;

        PlanId = plan.Id;
        PlanKey = plan.Key;
        Tokens = plan.FinalTokens;
    }

    /// <summary>
    /// Is the subscription expired.
    /// </summary>
    public bool IsExpired()
    {
        return RemainedTokens == 0 || DateTime.UtcNow >= EndAt;
    }

    public void ReNew(Plan plan)
    {
        var now = DateTime.UtcNow;
        UsedTokens = 0; // Reset usage
        Tokens = RemainedTokens + plan.FinalTokens;
        EndAt = EndAt.HasValue ? EndAt.Value.AddDays(30) : now.AddDays(30);
        Plan = plan;
        PlanKey = plan.Key;
        ObjectStorageBytesQuota = plan.ObjectStorageBytesQuota;
        ObjectStorageItemsQuota = plan.ObjectStorageItemsQuota;
    }

    public bool HasAvailableQuotaFor(long newBytes)
    {
        return (ObjectStorageItems < ObjectStorageItemsQuota) &&
            (ObjectStorageBytes + newBytes < ObjectStorageBytesQuota);
    }
}

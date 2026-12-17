using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;

namespace VatanAI.Core.Entity.Entities;

/// <summary>
/// A plan for subscription.
/// </summary>
/// <remarks>
/// We have 3 plans:
/// - Free: 0 USD, 1000 tokens monthly
/// - Basic: 20 USD, 20,000 tokens monthly (0% more credit)
/// - Pro: 50 USD, 60,000 tokens monthly  (10% more credit)
/// - Enterprise: 200 USD, 250,000 tokens monthly (20% more credit)
/// </remarks>
public class Plan : AppEntity
{
    public PlanKey Key { get; set; }
    public string Name { get; set; }
    public int DisplayOrder { get; set; }
    //public string? Tag { get; set; }
    public bool IsActive { get; set; }

    /// <summary>
    /// Price in IRR
    /// </summary>
    public long Price { get; set; }

    /// <summary>
    /// Base tokens included in plan (before bonus).
    /// </summary>
    public decimal BaseTokens { get; set; }

    /// <summary>
    /// Bonus percentage applied to base tokens.
    /// Example: 25 = +25%
    /// </summary>
    public decimal BonusPercent { get; set; }

    /// <summary>
    /// Object storage items quota for the plan.
    /// </summary>
    public int ObjectStorageItemsQuota { get; set; }

    /// <summary>
    /// Object storage bytes quota for the plan.
    /// </summary>
    public long ObjectStorageBytesQuota { get; set; }

    #region Computed Properties
    /// <summary>
    /// Gets the total number of tokens after applying the bonus percentage.
    /// </summary>
    public decimal FinalTokens => BaseTokens + (BaseTokens * BonusPercent / 100);
    #endregion


    #region Navigation Properties
    public List<Subscription> Subscriptions { get; set; } = new();
    #endregion

    public Plan()
    {
    }
}

/// <summary>
/// Plan data
/// Owned property (json)
/// </summary>
//public class PlanData
//{
//    public IEnumerable<PlanDataFeature> BusinessFeatures { get; set; }
//    public IEnumerable<PlanDataFeature> CustomerFeatures { get; set; }
//}


//public class PlanDataFeature
//{
//    public string Description { get; set; }

//    public PlanDataFeature(string description)
//    {
//        Description = description;
//    }
//}
using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;

namespace VatanAI.Core.Entity.Entities;

/// <summary>
/// Online Payment
/// </summary>
public class Payment : AppEntity
{
    /// <summary>
    /// The business that the payment is made to.
    /// </summary>
    public int BusinessId { get; set; }

    public int? BusinessMemberId { get; set; }
    //public int? CustomerId { get; set; }

    public int? InvoiceId { get; set; }

    /// <summary>
    /// Payment date (not record insertion time)
    /// </summary>
    public DateTime Date { get; set; }
    public Ipg Ipg { get; set; }
    public OnlinePaymentStatus Status { get; set; }
    public PaymentPurpose Purpose { get; set; }

    // Reserved for the future
    // For now, it is always IRR
    //public FiatCurrency Currency { get; set; }

    /// <summary>
    /// Payment amount in IRR
    /// </summary>
    public long Amount { get; set; }

    /// <summary>
    /// Internal tracking code of the payment
    /// </summary>
    public string TrackingCode { get; set; }
    public string? IpgTrackingCode { get; set; }

    public string? SecurityToken { get; set; }

    /// <summary>
    /// The plan we are purchasing
    /// </summary>
    public PlanKey? PlanKey { get; set; }


    #region Navigation Properties
    public Business Business { get; set; }
    public BusinessMember? BusinessMember { get; set; }
    public Invoice? Invoice { get; set; }
    #endregion


    public Payment()
    {
    }
}


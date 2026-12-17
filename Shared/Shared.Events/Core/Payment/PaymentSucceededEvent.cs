using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;

namespace VatanAI.Shared.Events.Payment;

/// <summary>
/// Event that is published when a payment is successfully completed. 
/// </summary>
public class PaymentSucceededEvent
{
    public int BusinessId { get; set; }

    public int? BusinessMemberId { get; set; }
    public int? InvoiceId { get; set; }

    public PaymentPurpose Purpose { get; set; }

    /// <summary>
    /// Internal TrackingCode
    /// </summary>
    public string TrackingCode { get; set; }
    public string? SecurityToken { get; set; }

    /// <summary>
    /// Ipg Tracking Code
    /// </summary>
    public string IpgTrackingCode { get; set; }

    /// <summary>
    /// Payment Date
    /// </summary>
    public DateTime Date { get; set; }

    /// <summary>
    /// Payment amount (IRR)
    /// </summary>
    public long Amount { get; set; }

    // Reserved for the future 
    //public FiatCurrency Currency { get; set; }

    public Ipg Ipg { get; set; }

    public PlanKey? PlanKey { get; set; }
}

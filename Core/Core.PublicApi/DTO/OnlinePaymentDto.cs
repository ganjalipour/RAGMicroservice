using System.ComponentModel.DataAnnotations;
using VatanAI.Shared.Common.VatanAIApplication.Enums;
using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;

namespace VatanAI.Core.PublicApi.Dto;

public class CreatePaymentDto
{
    [Required]
    public PlanKey PlanKey { get; set; }
}

public class OnlinePaymentDto
{
    public int UserId { get; set; }
    public int UserDisplayName { get; set; }
    public int? BusinessId { get; set; }
    public int? BusinessName { get; set; }
    public int? InvoiceId { get; set; }
    public OnlinePaymentStatus Status { get; set; }
    public DateTime CreateDate { get; set; }
    public Ipg Ipg { get; set; }
    public FiatCurrency Currency { get; set; }
    public long Amount { get; set; }
    public string TrackingCode { get; set; }

    public string? StripeSessionId { get; set; }
    public string? StripePaymentIntentId { get; set; }
}

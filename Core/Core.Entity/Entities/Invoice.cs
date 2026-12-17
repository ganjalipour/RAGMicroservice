using VatanAI.Shared.Common.VatanAIApplication.Enums;
using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;

namespace VatanAI.Core.Entity.Entities;

/// <summary>
/// Invoice
/// </summary>
public class Invoice : AppEntity
{
    public int BusinessId { get; set; }
    //public int? CustomerId { get; set; }

    public DateTime CreateAt { get; set; }
    public DateTime? ProcessDate { get; set; }
    public InvoiceType Type { get; set; }
    public bool IsPaid { get; set; }
    public FiatCurrency Currency { get; set; }
    public long Amount { get; set; }
    public string Description { get; set; }
    public InvoiceData Data { get; set; }

    public ICollection<Payment> Payments { get; set; }

    public Invoice()
    {
        Payments = new List<Payment>();
    }
}

public class InvoiceData
{
}


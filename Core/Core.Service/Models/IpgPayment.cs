namespace VatanAI.Core.Service.Models;

public class IpgPayment
{
    /// <summary>
    /// Ipg Payment ID
    /// </summary>
    public string Id { get; set; }

    public string? IpgUrl { get; set; }

    /// <summary>
    /// Payment amount
    /// </summary>
    public decimal Amount { get; set; }
    public string? Currency { get; set; }

    public IpgPayment(string id)
    {
        Id = id;
    }
}

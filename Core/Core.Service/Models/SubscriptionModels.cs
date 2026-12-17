namespace VatanAI.Core.Service.Models;

public class SubscriptionUpdateModel
{
    public int Id { get; set; }
    //public int PlanId { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public long CurrentPeriodTokens { get; set; }
    public long UsedTokens { get; set; }
}

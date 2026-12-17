using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;

namespace VatanAI.Core.PublicApi.Dto;

public class SubscriptionDto
{
    public DateTime StartAt { get; set; }
    public DateTime? EndAt { get; set; }
    //public decimal Tokens { get; set; }
    //public decimal UsedTokens { get; set; }
    //public decimal RemainedTokens { get; set; }
    public decimal RemainedCredits { get; set; }
    public decimal RemainedPercentage { get; set; }

    public bool IsExpired { get; set; }

    public PlanKey PlanKey { get; set; }
    public string PlanName { get; set; }
}

public class SubscriptionForAdminDto
{
    public int Id { get; set; }
    public int BusinessId { get; set; }
    public PlanKey PlanKey { get; set; }
    public DateTime CreateDate { get; set; }
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public decimal Tokens { get; set; }
    public decimal UsedTokens { get; set; }
    public decimal RemainedTokens { get; set; }
}

using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;

namespace VatanAI.Core.PublicApi.Dto;

public class PlanDto
{
    public int Id { get; set; }
    public PlanKey Key { get; set; }
    public string Name { get; set; }
    public long Price { get; set; }
    public decimal BaseTokens { get; set; }
    public decimal BonusPercent { get; set; }
    public bool IsActive { get; set; }

    public decimal FinalTokens => BaseTokens + (BaseTokens * BonusPercent / 100);
}

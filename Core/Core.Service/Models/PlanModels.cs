using VatanAI.Common;
namespace VatanAI.Core.Service.Models;

public class PlanUpdateModel : IWithId
{
    public int Id { get; set; }

    [MaxLength(20)]
    public string Name { get; set; }
    public long Price { get; set; }
    public long BaseTokens { get; set; }
    public int BonusPercent { get; set; }
}

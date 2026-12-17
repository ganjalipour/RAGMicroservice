namespace VatanAI.Core.PublicApi.Controllers;

using VatanAI.Core.PublicApi.Dto;
using VatanAI.Shared.Common.VatanAIApplication.Mvc;

[ApiController]
[Route("core/plans")]
public class PlansController(PlanService planService) : AppControllerBase
{
    [HttpGet("")]
    public async Task<IEnumerable<PlanDto>> ReadPageAsync()
    {
        return await planService.ReadAsync<PlanDto>(qm =>  qm.Where(x => x.IsActive).OrderBy(x => x.DisplayOrder));
    }
}
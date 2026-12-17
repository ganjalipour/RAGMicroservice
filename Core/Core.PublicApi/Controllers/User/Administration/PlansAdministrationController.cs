using VatanAI.Core.Service.Models;
using VatanAI.Shared.Common.VatanAIApplication.Mvc;

namespace VatanAI.Core.PublicApi.Controllers.User.Administration;

[ApiController]
//[Authorize(Roles = RoleNames.SystemAdministrator)]
[Route("billing/user/administration/plans")]
public class PlansAdministrationController(PlanService planService) : AppControllerBase
{
    [HttpGet("")]
    public async Task<DataResult<PlanDto>> ReadPageAsync([FromQuery] DataRequest request)
    {
        return await planService.ReadPageAsync<PlanDto>(request, qm => qm.OrderBy(x => x.Key));
    }

    [HttpGet]
    [Route("{id}")]
    public async Task<PlanDto> FindAsync(int id)
    {
        return await planService.FindAsync<PlanDto>(id);
    }

    [HttpPut]
    [Route("")]
    public async Task UpdateAsync(PlanUpdateModel model)
    {
        await planService.UpdateAsync(model.Id, model);
    }
}
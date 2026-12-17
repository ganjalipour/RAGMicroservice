using VatanAI.Core.Service.Models;
using VatanAI.Shared.Common.VatanAIApplication.Mvc;

namespace VatanAI.Core.PublicApi.Controllers.User.Administration;

[ApiController]
//[Authorize(Roles = RoleNames.SystemAdministrator)]
[Route("billing/user/administration/operationcosts")]
public class OperationCostAdministrationController(OperationCostService operationCostService) : AppControllerBase
{
    [HttpGet("")]
    public async Task<DataResult<OperationCostDto>> ReadPageAsync([FromQuery] DataRequest request)
    {
        return await operationCostService.ReadPageAsync<OperationCostDto>(request,
            qm => qm.OrderBy(x => x.IntegrationKey).ThenBy(x => x.Tag));
    }

    [HttpGet]
    [Route("{id}")]
    public async Task<OperationCostDto> FindAsync(int id)
    {
        return await operationCostService.FindAsync<OperationCostDto>(id);
    }

    [HttpPut]
    [Route("")]
    public async Task UpdateAsync(OperationCostUpdateModel model)
    {
        await operationCostService.UpdateAsync(model.Id, model);
    }
}
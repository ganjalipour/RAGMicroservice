using VatanAI.Core.Service.Models;
using VatanAI.Shared.Common.VatanAIApplication;
using VatanAI.Shared.Common.VatanAIApplication.Mvc;
namespace VatanAI.Core.PublicApi.Controllers.User.Administration;

[ApiController]
[Authorize(Roles = AppClaimNames.SystemAdministrator)]
[Route("core/user/administration/businesses")]
public class BusinessAdministrationController(BusinessService service) : AppControllerBase
{
    [HttpGet("")]
    public async Task<DataResult<BusinessDto>> ReadPageAsync([FromQuery] DataRequest request)
    {
        return await service.ReadPageAsync<BusinessDto>(request, qm => qm
            .OrderByDescending(x => x.CreatedAt));
    }

    [HttpGet("{id:int}")]
    public async Task<BusinessDto> FindAsync(int id)
    {
        return await service.FindAsync<BusinessDto>(id);
    }

    [HttpPut("")]
    public async Task UpdateAsync(BusinessUpdateModelForAdmin model)
    {
        await service.UpdateBusinessByAdminAsync(model);
    }
}
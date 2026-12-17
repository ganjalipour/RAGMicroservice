using VatanAI.Shared.Common.VatanAIApplication;
using VatanAI.Shared.Common.VatanAIApplication.Mvc;
namespace VatanAI.Core.PublicApi.Controllers.User.Administration;

[ApiController]
[Authorize(Roles = AppClaimNames.SystemAdministrator)]
[Route("core/user/administration/cities")]
public class CityAdministrationController(CityService service) : AppControllerBase
{
    [HttpGet("")]
    public async Task<DataResult<CityShortDto>> ReadPageAsync([FromQuery] DataRequest request)
    {
        return await service.ReadPageAsync<CityShortDto>(request, qm => qm.Include(x => x.Country));
    }

    [HttpGet]
    [Route("{id}")]
    public async Task<CityShortDto> FindAsync(int id)
    {
        return await service.SingleOrDefaultAsync<CityShortDto>(x => x.Id == id);
    }
}
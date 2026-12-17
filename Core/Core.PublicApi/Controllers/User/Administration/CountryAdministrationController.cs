using VatanAI.Shared.Common.VatanAIApplication;
using VatanAI.Shared.Common.VatanAIApplication.Mvc;

namespace VatanAI.Core.PublicApi.Controllers.User.Administration;

[ApiController]
[Authorize(Roles = AppClaimNames.SystemAdministrator)]
[Route("core/user/administration/countries")]
public class CountryAdministrationController(CountryService service) : AppControllerBase
{
    [HttpGet("")]
    public async Task<DataResult<CountryDto>> ReadPageAsync([FromQuery] DataRequest request)
    {
        return await service.ReadPageAsync<CountryDto>(request);
    }

    [HttpGet]
    [Route("{id}")]
    public async Task<CountryDto> FindAsync(int id)
    {
        return await service.SingleOrDefaultAsync<CountryDto>(x => x.Id == id);
    }
}
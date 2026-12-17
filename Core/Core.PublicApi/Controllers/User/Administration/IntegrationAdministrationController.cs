using VatanAI.Shared.Common.VatanAIApplication;
using VatanAI.Shared.Common.VatanAIApplication.Mvc;
namespace VatanAI.Core.PublicApi.Controllers.User.Administration;

[ApiController]
[Authorize(Roles = AppClaimNames.SystemAdministrator)]
[Route("core/user/administration/integrations")]
public class IntegrationAdministrationController(IntegrationService service) : AppControllerBase
{
    [HttpGet("")]
    public async Task<DataResult<IntegrationAdminDto>> ReadPageAsync([FromQuery] DataRequest request)
    {
        return await service.ReadPageAsync<IntegrationAdminDto>(request, qm => qm.OrderBy(x => x.DisplayOrder));
    }

    [HttpGet("{id:int}")]
    public async Task<IntegrationAdminDto> FindAsync(int id)
    {
        return await service.FindAsync<IntegrationAdminDto>(id);
    }

    [HttpPut("")]
    public async Task UpdateAsync(IntegrationUpdateDto dto)
    {
        await service.UpdateAsync(dto.Id, dto);
    }

    [HttpPost("count-instances")]
    public async Task UpdateCountersAsync()
    {
        await service.UpdateIntegrationInstanceCountersAsync();
    }
}
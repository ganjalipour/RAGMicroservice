using VatanAI.Shared.Common.VatanAIApplication.Mvc;

namespace VatanAI.Integrations.AI2.Controllers.User.Business;

[ApiController]
[Authorize(Roles = AppClaimNames.BusinessOwner)]
[Route("integrations/ai/user/business/configuration")]
public class ConfigurationController(ConfigurationService configurationService) : AppControllerBase
{
    [HttpGet("")]
    public async Task<ConfigurationDto?> GetAsync()
    {
        return await configurationService.SingleOrDefaultAsync<ConfigurationDto>(x => x.BusinessId == BusinessMember.BusinessId);
    }

    [HttpPut("")]
    public async Task UpdateConfigurationAsync(UpdateConfigurationModel model)
    {
        await configurationService.UpdateConfigurationAsync(BusinessMember.BusinessId, model);
    }

    [HttpPut("status")]
    public async Task UpdateAIStatusAsync([FromQuery(Name = "active")] bool isActive)
    {
        await configurationService.UpdateAIStatusAsync(BusinessMember.BusinessId, isActive);
    }


}

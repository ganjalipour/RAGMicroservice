namespace Integration.Bale.PublicApi.Controllers.user;

using VatanAI.Integration.Bale.Common.Service;
using VatanAI.Shared.Common.VatanAIApplication.Mvc;

[ApiController]
[Route("integrations/bale/api/platformbot/user/business")]
public class BusinessController(BusinessConfigurationService businessConfigurationService) : AppControllerBase
{
    [HttpGet("stats")]
    public async Task<object> GetBusinessConfigurationAsync()
    {
        var result = await businessConfigurationService.GetBusinessConfigurationAsync(BusinessMember.BusinessId);
        return new { Visits = result != null ? result.BotVisits : 0 };
    }
}
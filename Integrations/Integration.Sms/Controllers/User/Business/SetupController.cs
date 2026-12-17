using VatanAI.Shared.Common.VatanAIApplication;
using VatanAI.Shared.Common.VatanAIApplication.Mvc;
namespace VatanAI.Integration.Sms.Controllers.User.Business;

[ApiController]
[Authorize(Roles = AppClaimNames.BusinessOwner)]
[Route("integrations/sms/user/business/setup")]
public class SetupController() : AppControllerBase
{
    //[HttpGet("")]
    //public async Task<DataResult<IntegrationDto>> GetAsync([FromQuery] DataRequest request)
    //{
    //    return await integrationService.ReadPageAsync<IntegrationDto>(request);
    //}

}
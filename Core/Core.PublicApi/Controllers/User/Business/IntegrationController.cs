//using VatanAI.Shared.Common.VatanAIApplication;
//namespace VatanAI.Core.PublicApi.Controllers.User.Business;

//[ApiController]
//[Authorize(Roles = AppClaimNames.BusinessOwner)]
//[Route("core/user/business/integrations")]
//public class IntegrationController(IntegrationService integrationService) : AppControllerBase
//{
//    [HttpGet("")]
//    public async Task<DataResult<IntegrationDto>> GetAsync([FromQuery] DataRequest request)
//    {
//        return await integrationService.ReadPageAsync<IntegrationDto>(request);
//    }

//}
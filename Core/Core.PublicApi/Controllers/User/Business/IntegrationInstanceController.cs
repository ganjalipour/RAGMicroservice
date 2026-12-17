//using VatanAI.Shared.Common.VatanAIApplication;
//namespace VatanAI.Core.PublicApi.Controllers.User.Business;

//[ApiController]
//[Authorize(Roles = AppClaimNames.BusinessOwner)]
//[Route("core/user/business/integration-instances")]
//public class IntegrationsController(IntegrationInstanceService service) : AppControllerBase
//{
//    [HttpGet("")]
//    public async Task<DataResult<IntegrationInstanceDto>> GetAsync([FromQuery] DataRequest request)
//    {
//        return await service.ReadPageAsync<IntegrationInstanceDto>(request);
//    }

//    [HttpPost("manage/enable")]
//    public async Task EnableIntegrationInstance([FromQuery] IntegrationKey key)
//    {
//        await service.EnableInstanceAsync(UserIdentity.BusinessId!.Value, key);
//    }

//    [HttpPost("manage/disable")]
//    public async Task DisableIntegrationInstance([FromQuery] IntegrationKey key)
//    {
//        await service.DisableInstanceAsync(UserIdentity.BusinessId!.Value, key);
//    }
//}
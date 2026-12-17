using VatanAI.Core.Service.Models;
using VatanAI.Shared.Common.VatanAIApplication.Mvc;

namespace VatanAI.Core.PublicApi.Controllers.User.Administration;

[ApiController]
//[Authorize(Roles = RoleNames.SystemAdministrator)]
[Route("billing/user/administration/subscriptions")]
public class SubscriptionAdministrationController(SubscriptionService subscriptionService) : AppControllerBase
{
    [HttpGet("")]
    public async Task<DataResult<SubscriptionForAdminDto>> ReadPageAsync([FromQuery] DataRequest request)
    {
        return await subscriptionService.ReadPageAsync<SubscriptionForAdminDto>(request);
    }

    [HttpGet]
    [Route("{id}")]
    public async Task<SubscriptionForAdminDto> FindAsync(int id)
    {
        return await subscriptionService.FindAsync<SubscriptionForAdminDto>(id);
    }

    [HttpPut]
    [Route("")]
    public async Task UpdateAsync(SubscriptionUpdateModel model)
    {
        await subscriptionService.UpdateSubscriptionAsync(model);
    }
}
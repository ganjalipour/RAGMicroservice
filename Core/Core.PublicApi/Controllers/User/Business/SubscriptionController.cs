namespace VatanAI.Core.PublicApi.Controllers.User.Business;

using VatanAI.Shared.Common.VatanAIApplication;
using VatanAI.Shared.Common.VatanAIApplication.Mvc;

[ApiController]
[Authorize(Roles = AppClaimNames.BusinessOwner)]
[Route("core/user/business/subscription")]
public class SubscriptionController(SubscriptionService subscriptionService) : AppControllerBase
{
    [HttpGet("")]
    public async Task<SubscriptionDto> ReadPageAsync()
    {
        return await subscriptionService.SingleAsync<SubscriptionDto>(
            x => x.BusinessId == BusinessMember.BusinessId,
            qm => qm.Include(x => x.Plan));
    }
}
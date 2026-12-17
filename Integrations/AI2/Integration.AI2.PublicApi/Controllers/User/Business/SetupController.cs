namespace VatanAI.Integrations.AI2.Controllers.User.Business;

using VatanAI.Integration.AI2.Service;
using VatanAI.Shared.Common.VatanAIApplication;
using VatanAI.Shared.Common.VatanAIApplication.Mvc;

[ApiController]
[Authorize(Roles = AppClaimNames.BusinessOwner)]
[Route("integrations/ai/user/business/setup")]
public class SetupController(SetupService setupService) : AppControllerBase
{
    [HttpPost("")]
    public async Task SetupBusinessAsync()
    {
        await setupService.SetupAsync(BusinessMember.BusinessId);
    }
}
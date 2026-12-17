using VatanAI.Integration.Email.Services;
using VatanAI.Shared.Common.VatanAIApplication;
using VatanAI.Shared.Common.VatanAIApplication.Mvc;
namespace VatanAI.Integration.Email.Controllers;

[ApiController]
[Authorize(Roles = AppClaimNames.BusinessOwner)]
[Route("integrations/email/setup")]
public class SetupController(EmailSetupService emailSetupService) : AppControllerBase
{
    [HttpPost("")]
    public async Task SetupAsync(SetupEmailIntegrationDto dto)
    {
        await emailSetupService.SetupAsync(BusinessMember.BusinessId, dto);
    }

}
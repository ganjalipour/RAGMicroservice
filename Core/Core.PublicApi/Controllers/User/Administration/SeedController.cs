using VatanAI.Shared.Common.VatanAIApplication;
using VatanAI.Shared.Common.VatanAIApplication.Mvc;

namespace VatanAI.Core.PublicApi.Controllers.User.Administration;

[ApiController]
[Authorize(Roles = AppClaimNames.SystemAdministrator)]
[Route("core/user/administration/seed")]
public class SeedAdministrationController(SeedService seedService) : AppControllerBase
{
    [HttpPost("")]
    public async Task SeedDatabaseAsync()
    {
        await seedService.SeedDatabaseAsync();
    }
}
namespace Integration.Bale.PublicApi.Controllers;

using Integration.Bale.PublicApi.Dto;
using Microsoft.AspNetCore.DataProtection;
using VatanAI.Integration.Bale.Common.Data;
using VatanAI.Shared.Common.VatanAIApplication;
using VatanAI.Shared.Common.VatanAIApplication.Authentication;
using VatanAI.Shared.Common.VatanAIApplication.Mvc;

[ApiController]
[Route("integrations/bale/api/platformbot/auth")]
public class AuthenticationController(BaleDbContext dbContext) : AppControllerBase
{

    [HttpPost("signin")]
    [AllowAnonymous]
    public async Task<ActionResult> SignInAsync(SignInDto model)
    {
        // Verify data

        ///
        var chat = await dbContext.PlatformBotChats.SingleOrDefaultAsync(x => x.BaleUserId == model.BaleUserId);
        if (chat == null || !chat.BusinessMemberId.HasValue || !chat.BusinessId.HasValue)
        {
            return Unauthorized();
        }

        var cookieSecure = bool.Parse(Configuration["Authentication:Cookie:Secure"]);
        var cookieSameSite = Enum.Parse<SameSiteMode>(Configuration["Authentication:Cookie:SameSite"]);
        var cookieDomain = Configuration["Authentication:Cookie:Domain"];
        //string? cookieDomain = null;

        var token = await HttpContext.SignInBusinessMemberAsync(
            chat.BusinessId.Value,
            chat.BusinessMemberId.Value,
            [AppClaimNames.BusinessOwner],
            cookieSecure,
            cookieSameSite,
            cookieDomain);

        return Ok(new { token });
    }

    [HttpPost("signout")]
    [Authorize]
    public void SignOutUser()
    {
        HttpContext.SignOut();
    }
}
using VatanAI.Shared.Common.VatanAIApplication.Mvc;

namespace VatanAI.Core.PublicApi.Controllers;

[ApiController]
[Route("core/auth")]
public class AuthenticationController(
    IConfiguration configuration) : AppControllerBase
{
    public readonly string jwtSigningKey = configuration.GetRequiredSection("Global:Authentication:Jwt:Key").Value!;


    //[HttpPost("signin/bale/member")]
    //[AllowAnonymous]
    //public async Task<ActionResult> SigninBusinessMemberAsync(SigninByBaleModel model)
    //{
    //    var member = await baleAuthService.SigninBusinessMemberAsync(model);
    //    var identity = new UserIdentity(member.UserId!.Value, member.BusinessId, member.Id, [AppClaimNames.BusinessOwner]);

    //    if (identity == null)
    //    {
    //        return Unauthorized();
    //    }
    //    else
    //    {
    //        await HttpContext.JwtSignInAsync(identity, jwtSigningKey);
    //        return Ok();
    //    }
    //}

    //[HttpPost("signout")]
    //[Authorize]
    //public void SignOutUser()
    //{
    //    HttpContext.SignOut();
    //}
}
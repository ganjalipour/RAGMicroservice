using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using System.Data;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using VatanAI.Shared.Common.Security;
using VatanAI.Shared.Common.VatanAIApplication.Authentication.UserIdentity;

namespace VatanAI.Shared.Common.VatanAIApplication.Authentication;

public static class HttpContextExtensions
{
    public static string cookieName = "_at";
    public static string jwtClaimIssuer = "https://vatanaibot.ir";
    public static string jwtClaimAudience = "https://vatanaibot.ir";
    public static string businessIdClaimName = "_BID";
    public static string businessMemberIdClaimName = "_BMID";

    public static async Task<string> SignInBusinessMemberAsync(
        this HttpContext httpContext, 
        int businessId, 
        int businessMemberId, 
        IEnumerable<string> roles, 
        bool cookieSecure,
        SameSiteMode cookieSameSite, 
        string cookieDomain)
    {
        var serviceProvider = httpContext.RequestServices;
        var configuration = serviceProvider.GetRequiredService<IConfiguration>();
        var environment = serviceProvider.GetRequiredService<IHostEnvironment>();

        var isProduction = environment.IsProduction();
        string jwtSigningKey = configuration.GetRequiredSection("Global:Authentication:Jwt:Key").Value!;
        var authSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSigningKey));
        var signingCredentials = new SigningCredentials(authSigningKey, SecurityAlgorithms.HmacSha256);
        var claims = new List<Claim>
        {
            //new Claim(ClaimTypes.Name, userId.ToString()),
            new Claim(businessIdClaimName, businessId.ToString()),
            new Claim(businessMemberIdClaimName, businessMemberId.ToString())
        };

        roles.ForEach(role => claims.Add(new Claim(ClaimTypes.Role, role)));

        var token = new JwtSecurityToken(
            issuer: jwtClaimIssuer,
            audience: jwtClaimAudience,
            signingCredentials: signingCredentials,
            expires: DateTime.UtcNow.AddDays(90),
            claims: claims
        );

        var jwtToken = new JwtSecurityTokenHandler().WriteToken(token);

        // Set the JWT in a cookie
        httpContext.Response.Cookies.Append(cookieName, jwtToken, new CookieOptions
        {
            HttpOnly = true,
            Expires = null, // Expires when browser widnow is closed
            //Expires = DateTimeOffset.UtcNow.AddDays(30),
            Path = "/",
            Secure = cookieSecure,
            SameSite = cookieSameSite,
            Domain = cookieDomain,
        });

        return jwtToken;
    }

    public static BusinessMemberUserIdentity GetBusinessMember(this HttpContext httpContext)
    {
        if (httpContext.User.Identity == null)
            throw new InvalidOperationException();

        //var userId = int.Parse(httpContext.User.FindFirstValue(ClaimTypes.Name));
        var businessId = int.Parse(httpContext.User.FindFirstValue(businessIdClaimName));
        var businessMemberId = int.Parse(httpContext.User.FindFirstValue(businessMemberIdClaimName));

        // Read roles
        var roles = httpContext.User.Claims
            .Where(x => x.Type == ClaimTypes.Role)
            .Select(claim => claim.Value)
            .ToArray();

        return new BusinessMemberUserIdentity(businessId, businessMemberId, roles);
    }

    public static void SignOut(this HttpContext httpContext)
    {
        httpContext.Response.Cookies.Delete(cookieName);
    }
}
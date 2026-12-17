using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Hosting;
using VatanAI.Shared.Common.ObjectStorage;
using VatanAI.Shared.Common.VatanAIApplication.Authentication;
using VatanAI.Shared.Common.VatanAIApplication.Authentication.UserIdentity;
namespace VatanAI.Shared.Common.VatanAIApplication.Mvc;

public class AppControllerBase : ControllerBase
{
    public bool IsAuthenticated => base.User.Identity?.IsAuthenticated ?? false;
    public BusinessMemberUserIdentity BusinessMember => HttpContext.GetBusinessMember();

    public IMapper Mapper => HttpContext.RequestServices.GetRequiredService<IMapper>();
    protected bool IsProduction => HttpContext.RequestServices.GetRequiredService<IWebHostEnvironment>().IsProduction();
    protected bool IsDevelopment => HttpContext.RequestServices.GetRequiredService<IWebHostEnvironment>().IsDevelopment();
    protected IConfiguration Configuration => HttpContext.RequestServices.GetRequiredService<IConfiguration>();
    protected IWebHostEnvironment HostEnvironment => HttpContext.RequestServices.GetRequiredService<IWebHostEnvironment>();

    public AppControllerBase()
    {
    }
}

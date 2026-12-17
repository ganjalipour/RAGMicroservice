using VatanAI.Integration.Bale.Common.Data;
using VatanAI.Shared.Common.VatanAIApplication.Mvc;

namespace Integration.Bale.PublicApi.Controllers.Development;

/// <summary>
/// We use this controller to expose some development data for testing and debugging purposes.
/// It is only available in DEBUG builds and is protected by an "IsDevelopment" check to ensure it is not accessible in production environments.
/// </summary>
/// 
#if DEBUG
[ApiController]
[AllowAnonymous]
[Route("integrations/bale/api/dev")]
public class DevelopmentController(BaleDbContext dbContext) : AppControllerBase
{
    [HttpGet("a84d7cvfgh")]
    public async Task<object> GetDevelopmentDataAsync()
    {
        if (IsDevelopment)
        {
            var chats = await dbContext.PlatformBotChats.ToListAsync();

            return new
            {
                Chats = chats.Select(x => new
                {
                    Id = x.Id,
                    UserId = x.BaleUserId,
                    UserName = x.UserName,
                    FirstName = x.FirstName,
                }),
            };
        }
        else
        {
            throw new InvalidOperationException("Dev data not available");
        }
    }
}

#endif
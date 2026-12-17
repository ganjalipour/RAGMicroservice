namespace VatanAI.Core.PublicApi.Controllers.User.Business;

using VatanAI.Core.PublicApi.Dto;
using VatanAI.Core.Service.Services;
using VatanAI.Shared.Common.VatanAIApplication.Mvc;

[Route("core/user/business/members")]
[ApiController]
[Authorize]
public class BusinessMemberController(BusinessMemberService businessMemberService) : AppControllerBase
{
    [HttpGet("me")]
    public async Task<BusinessMemberDto> GetUserAsync()
    {
        return await businessMemberService.SingleAsync<BusinessMemberDto>(
            x => x.Id == BusinessMember.BusinessMemberId,
            qm => qm.Include(x => x.User).Include(x => x.Business));
    }
}

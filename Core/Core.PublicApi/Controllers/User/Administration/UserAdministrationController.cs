using VatanAI.Shared.Common.VatanAIApplication;
using VatanAI.Shared.Common.VatanAIApplication.Mvc;
namespace VatanAI.Core.PublicApi.Controllers.User.Administration;

[ApiController]
[Authorize(Roles = AppClaimNames.SystemAdministrator)]
[Route("core/user/administration/users")]
public class UserAdministrationController(UserService service) : AppControllerBase
{
    [HttpGet("")]
    public async Task<DataResult<UserDto>> ReadAsync([FromQuery] DataRequest request)
    {
        return await service.ReadPageAsync<UserDto>(request, qm => qm.OrderByDescending(x => x.Id));
    }

    [HttpGet("{id}")]
    public async Task<UserDto> FindAsync(int id)
    {
        return await service.SingleOrDefaultAsync<UserDto>(x => x.Id == id);
    }

    // [HttpPost("")]
    // public async Task<object> InsertAsync(UserDto dto)
    // {
    //     return await service.InsertAsync(dto);
    // }

    //[HttpPut("")]
    //public async Task UpdateAsync(UserDto dto)
    //{
    //	await service.UpdateAsync(dto);
    //}
}
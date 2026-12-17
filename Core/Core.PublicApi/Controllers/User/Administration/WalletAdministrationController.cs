using VatanAI.Shared.Common.VatanAIApplication.Mvc;

namespace VatanAI.Core.PublicApi.Controllers.User.Administration;

[ApiController]
//[Authorize(Roles = RoleNames.SystemAdministrator)]
[Route("billing/user/administration/wallets")]
public class WalletAdministrationController(WalletService walletService, TransactionService transactionService) : AppControllerBase
{
    [HttpGet("")]
    public async Task<DataResult<WalletDto>> ReadPageAsync([FromQuery] DataRequest request)
    {
        return await walletService.ReadPageAsync<WalletDto>(request);
    }

    //[HttpGet]
    //[Route("{id}")]
    //public async Task<WalletDto> FindAsync(int id)
    //{
    //    return await walletService.FindAsync<WalletDto>(id);
    //}

    [HttpGet("{walletId}/transactions")]
    public async Task<DataResult<TransactionDto>> ReadPageAsync(int walletId, [FromQuery] DataRequest request)
    {
        return await transactionService.ReadPageAsync<TransactionDto>(request, qm => qm.Where(x => x.WalletId == walletId));
    }
}
using VatanAI.Shared.Common.VatanAIApplication.Mvc;

namespace VatanAI.Core.PublicApi.Controllers.User.Administration;

[ApiController]
//[Authorize(Roles = RoleNames.SystemAdministrator)]
[Route("payment/user/administration/payments")]
public class PaymentAdministrationController(OnlinePaymentService onlinePaymentService) : AppControllerBase
{
    [HttpGet("")]
    public async Task<DataResult<OnlinePaymentDto>> ReadPageAsync([FromQuery] DataRequest request)
    {
        return await onlinePaymentService.ReadPageAsync<OnlinePaymentDto>(request);
    }

    //[HttpGet]
    //[Route("{id}")]
    //public async Task<PlanDto> FindAsync(int id)
    //{
    //    return await planService.FindAsync<PlanDto>(id);
    //}

    //[HttpPut]
    //[Route("")]
    //public async Task UpdateAsync(PlanUpdateModel model)
    //{
    //    await planService.UpdateAsync(model, model.Id);
    //}
}
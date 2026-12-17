using VatanAI.Core.Service.Models;
using VatanAI.Shared.Common.VatanAIApplication;
using VatanAI.Shared.Common.VatanAIApplication.Mvc;
using VatanAI.Shared.Grpc.Core;
using GrpcCustomerDto = VatanAI.Shared.Grpc.Core.CustomerDto;
using GrpcCustomerService = VatanAI.Shared.Grpc.Core.CustomerService;

namespace VatanAI.Core.PublicApi.Controllers.User.Business;

[ApiController]
[Authorize(Roles = AppClaimNames.BusinessOwner)]
[Route("core/user/business/customers")]
public class CustomerController(GrpcCustomerService.CustomerServiceClient customerClient) : AppControllerBase
{
    [HttpGet("")]
    public async Task<ListCustomersResponse> ReadPageAsync([FromQuery] int page = 1, [FromQuery] int pageSize = 20, [FromQuery] string? search = null)
    {
        return await customerClient.ListCustomersAsync(new ListCustomersRequest
        {
            BusinessId = BusinessMember.BusinessId,
            Page = page,
            PageSize = pageSize,
            Search = search ?? ""
        });
    }

    [HttpGet("{id:int}")]
    public async Task<GrpcCustomerDto> GetByIdAsync(int id)
    {
        var businessId = BusinessMember.BusinessId;

        return await customerClient.GetCustomerAsync(new GetCustomerRequest
        {
            Id = id,
            BusinessId = businessId
        });
    }

    [HttpPost("")]
    public async Task<GrpcCustomerDto> InsertAsync(CustomerCreateModel model)
    {
        return await customerClient.CreateCustomerAsync(new CreateCustomerRequest
        {
            BusinessId = BusinessMember.BusinessId,
            FirstName = model.FirstName ?? "",
            LastName = model.LastName ?? "",
            Email = model.Email ?? "",
            PhoneNumber = model.PhoneNumber ?? "",
            Birthday = model.Birthday?.ToString("yyyy-MM-dd") ?? "",
            Sexuality = model.Sexuality.HasValue ? (int)model.Sexuality.Value : 0,
        });
    }

    [HttpPut("")]
    public async Task<GrpcCustomerDto> UpdateAsync(CustomerUpdateModel model)
    {
        return await customerClient.UpdateCustomerAsync(new UpdateCustomerRequest
        {
            Id = model.Id,
            BusinessId = BusinessMember.BusinessId,
            FirstName = model.FirstName ?? "",
            LastName = model.LastName ?? "",
            Email = model.Email ?? "",
            PhoneNumber = model.PhoneNumber ?? "",
            Birthday = model.Birthday?.ToString("yyyy-MM-dd") ?? "",
            Sexuality = model.Sexuality.HasValue ? (int)model.Sexuality.Value : 0,
        });
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> DeleteAsync(int id)
    {
        var response = await customerClient.DeleteCustomerAsync(new DeleteCustomerRequest
        {
            Id = id,
            BusinessId = BusinessMember.BusinessId
        });

        return response.Success ? Ok() : NotFound();
    }
}

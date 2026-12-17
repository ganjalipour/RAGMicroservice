using VatanAI.Core.Service.Models;
using VatanAI.Shared.Common.VatanAIApplication;
using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;
using VatanAI.Shared.Common.VatanAIApplication.Mvc;

namespace VatanAI.Core.PublicApi.Controllers.User.Business;

[ApiController]
[Authorize(Roles = AppClaimNames.BusinessOwner)]
[Route("core/user/business")]
public class BusinessController(
    BusinessDataItemService businessDataItemService,
    BusinessService businessService) : AppControllerBase
{
    [HttpGet("")]
    public async Task<BusinessDto> GetAsync()
    {
        return await businessService.SingleAsync<BusinessDto>(x => x.Id == BusinessMember.BusinessId);
    }

    [HttpPut("setup")]
    public async Task SetupBusinessAsync(BusinessSetupModel model)
    {
        await businessService.SetupBusinessAsync(BusinessMember.BusinessId, model);
    }

    [HttpPut("profile")]
    public async Task UpdateBasicInfoAsync(BusinessProfileUpdateModel model)
    {
        await businessService.UpdateWebPageAsync(BusinessMember.BusinessId, model);
    }

    [HttpPut("basic")]
    public async Task UpdateBasicInfoAsync(BusinessBasicInfoUpdateModel model)
    {
        await businessService.UpdateBasicInfoAsync(BusinessMember.BusinessId, model);
    }

    [HttpPut("location")]
    public async Task UpdateLocationAsync(BusinessLocationUpdateModel model)
    {
        await businessService.UpdateLocationAsync(BusinessMember.BusinessId, model);
    }

    [HttpPut("working-hours")]
    public async Task UpdateWorkingHoursAsync(BusinessWorkingHoursUpdateModel model)
    {
        await businessService.UpdateAsync(BusinessMember.BusinessId, model);
    }

    [HttpPut("social-networks")]
    public async Task UpdateContactsAsync(BusinessSocialNetworksUpdateModel model)
    {
        await businessService.UpdateSocialNetworksAsync(BusinessMember.BusinessId, model);
    }

    [HttpPut("contacts")]
    public async Task UpdateContactsAsync(BusinessContactsUpdateModel model)
    {
        await businessService.UpdateContactsAsync(BusinessMember.BusinessId, model);
    }

    [HttpGet("dataitem")]
    public async Task<BusinessDataItemDto> GetDataItemAsync([FromQuery] BusinessDataItemType type)
    {
        var item = await businessDataItemService.GetBusinessDataItemAsync(BusinessMember.BusinessId, type);
        return new BusinessDataItemDto(type, item?.Value);
    }

    [HttpPut("dataitem")]
    public async Task UpdateDataItemAsync(BusinessDataItemUpdateModel model)
    {
        await businessDataItemService.UpdateDataItemAsync(BusinessMember.BusinessId, model);
    }
}
//using VatanAI.Core.PublicApi.Dto;

//namespace VatanAI.Core.PublicApi.Controllers.User.Business;

//[ApiController]
//[Authorize(Roles = RoleNames.BusinessOwner)]
//[Route("c/user/business/services")]
//public class ServiceController(ServiceCatalogService serviceService) : AppControllerBase
//{
//    [HttpGet("")]
//    public async Task<DataResult<ServiceDto>> ReadPageAsync([FromQuery] DataRequest request)
//    {
//        return await serviceService.ReadPageAsync<ServiceDto>(x => x.BusinessId == UserInfo.BusinessId, request,
//            qm => qm.Include(x => x.ServiceCategory));
//    }

//    //[HttpGet("{id}")]
//    //public async Task<ServiceDto> GetAsync()
//    //{
//    //}


//    [HttpPost("")]
//    public async Task CreateAsync(ServiceCreateModel model)
//    {
//        await serviceService.CreateAsync(model, UserInfo.BusinessId!.Value);
//    }

//    [HttpPut("")]
//    public async Task UpdateAsync(ServiceEditModel model)
//    {
//        await serviceService.UpdateAsync(model, UserInfo.BusinessId!.Value);
//    }

//    [HttpDelete("{id}")]
//    public async Task DeleteAsync(int id)
//    {
//        await serviceService.DeleteAsync(id, x => x.BusinessId == UserInfo.BusinessId!.Value);
//    }

//}
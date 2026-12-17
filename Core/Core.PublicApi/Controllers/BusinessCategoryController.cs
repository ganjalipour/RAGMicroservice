using VatanAI.Shared.Common.VatanAIApplication.Mvc;

namespace VatanAI.Core.PublicApi.Controllers;

[ApiController]
[AllowAnonymous]
[Route("core/business-categories")]
public class BusinessCategoryController(BusinessCategoryService categoryService) : AppControllerBase
{
    [HttpGet("")]
    public async Task<DataResult<BusinessCategoryDto>> Get([FromQuery] DataRequest request)
    {
        return await categoryService.ReadPageAsync<BusinessCategoryDto>(request);
    }
}
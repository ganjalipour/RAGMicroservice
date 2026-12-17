//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using VatanAI.Core.PublicApi.Dto;

//namespace VatanAI.Core.PublicApi.Controllers
//{
//    [ApiController]
//    [AllowAnonymous]
//    [Route("commerce/categories")]
//    public class CategoryController(CategoryService categoryService) : AppControllerBase
//    {
//        [HttpGet("")]
//        public async Task<DataResult<ServiceCategoryDto>> Get([FromQuery] DataRequest request)
//        {
//            var result = await categoryService.ReadPageAsync(request, qm =>
//                qm.Where(x => x.ParentId == null).Include(x => x.Children));
//            return Mapper.MapDataResult<ServiceCategory, ServiceCategoryDto>(result);
//        }

//        [HttpGet("all")]
//        public async Task<List<ServiceCategoryDto>> GetAll()
//        {
//            var categories = await categoryService.ReadAsync(filter: null, qm => qm.OrderBy(x => x.Name));
//            return Mapper.Map<List<ServiceCategoryDto>>(categories);
//        }
//    }
//}
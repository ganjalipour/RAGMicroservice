//using VatanAI.Core.Service.Services;

//namespace VatanAI.Core.PublicApi.Controllers;

//[Route("core/businesses")]
//[ApiController]
//[AllowAnonymous]
//public class PublicBusinessController(BusinessService businessService) : AppControllerBase
//{
//    [HttpGet("{businessSlug}")]
//    public async Task<ActionResult> FindBusiness(string businessSlug)
//    {
//        //var business = await businessService.DbSet
//        //    //.Include(x => x.City!.Country)
//        //    .SingleOrDefaultAsync(x => x.BusinessWebSite.Slug == businessSlug.ToLower());

//        // if (business == null) 
//            return NotFound();

//        //var owner = business.BusinessMembers.Single();
//        //var dto = Mapper.Map<BusinessPublicDto>(business);
//        ////dto.LogoUrl = owner.AvatarObjectKey == null ? null : Oss.PublicBucket.GetCdnDownloadUrl(owner.AvatarObjectKey);

//        //return Ok(dto);
//    }
//}

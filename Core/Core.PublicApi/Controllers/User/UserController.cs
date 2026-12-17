//using VatanAI.Core.Service.Models;

//namespace VatanAI.Core.PublicApi.Controllers.User;

//[Route("core/user")]
//[ApiController]
//[Authorize]
//public class UserController(UserService userService, ObjectStorageService oss) : AppControllerBase
//{

//    [HttpGet]
//    [Route("profile")]
//    public async Task<UserProfileDto> GetUserProfileAsync()
//    {
//        var user = await userService.DbSet.SingleAsync(x => x.Id == UserIdentity.UserId);
//        var dto = Mapper.Map<UserProfileDto>(user);
//        if (user.AvatarObjectKey != null)
//        {
//            dto.ImageUrl = oss.PublicBucket.GetCdnDownloadUrl(user.AvatarObjectKey);
//        }

//        return dto;
//    }

//    [HttpPut("basic-info")]
//    public async Task UpdateBasicInfoAsync(UserUpdateBasicInfoModel model)
//    {
//        await userService.UpdateAsync(UserIdentity.UserId, model);
//    }


//    [HttpPut("social-networks")]
//    public async Task UpdateContactsAsync(UserUpdateSocialNetworksModel model)
//    {
//        await userService.UpdateAsync(UserIdentity.UserId, model);
//    }

//    [HttpPut("image")]
//    public async Task<UserProfileDto> UpdateprofileImageAsync([FromForm] UserUpdateProfileImageModel model)
//    {
//        var user = await userService.UpdateProfileImageAsync(UserIdentity.UserId, model);
//        var dto = Mapper.Map<UserProfileDto>(user);
//        dto.ImageUrl = user.AvatarObjectKey == null ? null : oss.PublicBucket.GetCdnDownloadUrl(user.AvatarObjectKey);
//        return dto;
//    }
//}

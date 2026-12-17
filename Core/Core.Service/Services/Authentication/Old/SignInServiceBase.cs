//using Dot0.ObjectStorage.S3;
//using VatanAI.Shared.Events.Core;
//namespace VatanAI.Core.Service.Authentication;

//public class SignInServiceBase(IServiceProvider serviceProvider) : CoreServiceBase<User>(serviceProvider)
//{
//    public async Task<User> SignUpAsync(
//        bool isBusinessOwner,
//        string displayName,
//        string firstName,
//        string lastName,
//        string email,
//        string? userPictureUrl,
//        string? linkedinUserId = null,
//        string? googleUserId = null,
//        string? facebookUserId = null)
//    {
//        string imageObjectKey = null;
//        if (userPictureUrl != null)
//        {
//            imageObjectKey = ObjectStorageService.GenerateObjectKey();
//            var saved = await S3.TryDownloadAndPutAsync(userPictureUrl, ObjectStorageService.PublicBucket.Name, imageObjectKey);
//            imageObjectKey = saved ? imageObjectKey : null;
//        }

//        var user = new User(firstName, lastName)
//        {
//            LinkedinUserId = linkedinUserId,
//            GoogleUserId = googleUserId,
//            FacebookUserId = facebookUserId,

//            CreatedAt = DateTime.UtcNow,
//            FirstName = firstName,
//            LastName = lastName,
//            Email = email,
//            IsEmailVerified = true,
//            AvatarObjectKey = imageObjectKey
//        };

//        SpecialUsers.SetRoles(user);

//        //if (isBusinessOwner && !user.IsInRole(ApplicationRoles.SystemAdministrator))
//        //{
//        //    user.Business = new Business(null);
//        //    user.RoleCodes.Add(ApplicationRoles.BusinessOwner.Code);
//        //}

//        DbSet.Add(user);
//        await DbContext.SaveChangesAsync();

//        var signupEvent = Mapper.Map<UserSignedUpEvent>(user);
//        await PublishEndpoint.Publish(signupEvent);
//        return user;
//    }

//    public async Task<User> SignInAsync(User user)
//    {
//        user.LastLoginDate = DateTime.UtcNow;
//        await DbContext.SaveChangesAsync();

//        var signinEvent = Mapper.Map<UserSignedInEvent>(user);
//        await PublishEndpoint.Publish(signinEvent);
//        return user;
//    }
//}
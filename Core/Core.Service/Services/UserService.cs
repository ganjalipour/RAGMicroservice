using Amazon.S3;
using Dot0.Drawing;
using Dot0.ObjectStorage.S3;
using System.Drawing;
using VatanAI.Core.Service.Models;
using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;

namespace VatanAI.Core.Service.Services;

[AutoRegister]
public class UserService(
    IServiceProvider serviceProvider,
    IAmazonS3 s3,
    ObjectStorageService oss
) : CoreServiceBase<User>(serviceProvider)
{
    public async Task<User> UpdateProfileImageAsync(int userId, UserUpdateProfileImageModel model)
    {
        var user = await DbContext.Users.SingleAsync(x => x.Id == userId);
        var oldAvatarObjectKey = user.AvatarObjectKey;

        // Crop and resize the image
        using var imageStream = model.Image.OpenReadStream();
        using var croppedImage = await ImageUtils.ProcessImageAsync(imageStream, model.Crop, new Size(600, 600), ImageFormat.WebP);

        // Upload new image
        user.AvatarObjectKey = oss.GenerateObjectKey();
        await s3.PutObjectAsync(oss.PublicBucket.Name, user.AvatarObjectKey, croppedImage, "image/webp");

        await DbContext.SaveChangesAsync();

        // Delete old image
        if (!string.IsNullOrEmpty(oldAvatarObjectKey))
        {
            try
            {
                await s3.DeleteObjectAsync(oss.PublicBucket.Name, oldAvatarObjectKey);
            }
            catch
            {
                // Log error but do not fail the operation
            }
        }

        return user;
    }

    public async Task<User?> FindByMobileNumberAsync(string mobileNumber)
    {
        return await DbContext.Users.SingleOrDefaultAsync(x => x.MobileNumber == mobileNumber);
    }


    public async Task<User> GetByMobileNumberAsync(string mobileNumber)
    {
        return await DbContext.Users.SingleAsync(x => x.MobileNumber == mobileNumber);
    }

    public async Task<User> CreateUserAsync(string mobileNumber, RoleCode roleCode, long baleUserId,  string? firstName, string? lastName)
    {
        var user = await DbContext.Users.SingleOrDefaultAsync(x => x.MobileNumber == mobileNumber);

        if (user != null)
        {
            return user;
        }

        var role = await DbContext.Roles.SingleAsync(x => x.Code == roleCode);

        user = new User(mobileNumber, firstName, lastName)
        {
            CreatedAt = DateTime.UtcNow,
            MobileNumber = mobileNumber,
            BaleUserId = baleUserId,
            FirstName = firstName,
            LastName = lastName,
            Roles = [role]
        };

        DbContext.Users.Add(user);
        await DbContext.SaveChangesAsync();

        return user;
    }
}

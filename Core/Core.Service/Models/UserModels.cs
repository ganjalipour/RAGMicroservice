using Microsoft.AspNetCore.Http;
using System.Drawing;

namespace VatanAI.Core.Service.Models;

public class UserUpdateSocialNetworksModel
{
    //public SocialNetworks SocialNetworks { get; set; }
}

public class UserUpdateBasicInfoModel
{
    [MaxLength(40)]
    public string DisplayName { get; set; }

    [MaxLength(100)]
    public string? Headline { get; set; }

    [MaxLength(1000)]
    public string? Description { get; set; }
}

public class UserUpdateProfileImageModel
{
    public IFormFile Image { get; set; }
    public int CropX { get; set; }
    public int CropY { get; set; }
    public int CropWidth { get; set; }
    public int CropHeight { get; set; }

    public Rectangle Crop => new Rectangle(CropX, CropY, CropWidth, CropHeight);
}
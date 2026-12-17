namespace VatanAI.Core.PublicApi.Dto;

public class UserDto
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? MobileNumber { get; set; }
}

public class UserProfileDto
{
    public string MobileNumber { get; set; }
    public string? Email { get; set; }
    public string? DisplayName { get; set; }
    public string? Headline { get; set; }
    public SocialNetworksDto SocialNetworks { get; set; }

    public string? ImageUrl { get; set; }
    public ICollection<string> Roles { get; set; }
}

//public class UserViewForAdminDto : UserViewDto
//{
//    public string? TelegramUserName { get; set; }
//    public string? TelegramUrl => TelegramUserName != null ? Common.TelegramAPI.TelegramUrl.GetWebLink(TelegramUserName) : null;
//}


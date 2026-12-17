using System.Text.Json.Serialization;
namespace Integration.Bale.PublicApi.Dto;

public class UserInformationDto
{
    public string? DisplayName { get; set; }
    public string? BusinessName { get; set; }
}

public class UserDto
{
    public int Id { get; set; }
    public string UserName { get; set; }
    public int BusinessId { get; set; }
    public string? Email { get; set; }
    public bool IsEmailVerified { get; set; }
    public DateTime CreateDate { get; set; }
    public DateTime? LastLoginDate { get; set; }
    public string? DisplayName { get; set; }
    [JsonPropertyName("cl")]
    public ICollection<string> Roles { get; set; } = new List<string>();
}

public class UserProfileDto
{
    public string UserName { get; set; }
    public string? Email { get; set; }
    public string? DisplayName { get; set; }
    public string? Headline { get; set; }
    //public SocialNetworksDto SocialNetworks { get; set; }

    public string? ImageUrl { get; set; }
    public ICollection<string> Roles { get; set; }
}

//public class UserViewForAdminDto : UserViewDto
//{
//    public string? TelegramUserName { get; set; }
//    public string? TelegramUrl => TelegramUserName != null ? Common.TelegramAPI.TelegramUrl.GetWebLink(TelegramUserName) : null;
//}


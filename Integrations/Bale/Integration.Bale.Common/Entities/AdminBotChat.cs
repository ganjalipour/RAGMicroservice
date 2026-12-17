namespace VatanAI.Integration.Bale.Common.Entities;

/// <summary>
/// A chat in AdminBot
/// </summary>
public class AdminBotChat : AppEntity
{
    /// <summary>
    /// ID of the User in Core microservice.
    /// </summary>
    public int CoreUserId { get; set; }

    /// <summary>
    /// ID of the user in Bale (WebAppUser.id field)
    /// </summary>
    public long BaleUserId { get; set; }

    /// <summary>
    /// ID of the user chat in Bale
    /// </summary>
    public long ChatId { get; set; }

    public string MobileNumber { get; set; }

    /// <summary>
    /// Username of the user in Bale (WebAppUser.username field)
    /// </summary>
    public string? UserName { get; set; }

    /// <summary>
    /// FirstName of the user in Bale (WebAppUser.first_name field)
    /// </summary>
    public string? FirstName { get; set; }

    public DateTime CreatedAt { get; set; }

    public AdminBotChat()
    {
    }

    public AdminBotChat(int coreUserId)
    {
        CoreUserId = coreUserId;
        CreatedAt = DateTime.UtcNow;
    }
}

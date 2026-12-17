namespace VatanAI.Integration.Bale.Common.Entities;

/// <summary>
/// A chat in business bots 
/// </summary>
public class BusinessBotChat : AppEntity
{
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// ID of the user chat in Bale
    /// </summary>
    public long ChatId { get; set; }

    /// <summary>
    /// ID of the user in Bale (WebAppUser.id field)
    /// </summary>
    public long BaleUserId { get; set; }

    /// <summary>
    /// Username of the user in Bale (WebAppUser.username field)
    /// </summary>
    public string? UserName { get; set; }

    /// <summary>
    /// FirstName of the user in Bale (WebAppUser.first_name field)
    /// </summary>
    public string? FirstName { get; set; }

    public BusinessBotChat()
    {
    }

    public BusinessBotChat(long userId, long chatId, string? userName = default, string? firstName = default)
    {
        BaleUserId = userId;
        ChatId = chatId;
        UserName = userName;
        FirstName = firstName;
    }
}

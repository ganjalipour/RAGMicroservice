namespace VatanAI.Integration.Bale.Common.Entities;

/// <summary>
/// A chat in PlatformBot
/// </summary>
public class PlatformBotChat : AppEntity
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
    public string MobileNumber { get; set; }

    /// <summary>
    /// Username of the user in Bale (WebAppUser.username field)
    /// </summary>
    public string? UserName { get; set; }

    /// <summary>
    /// FirstName of the user in Bale (WebAppUser.first_name field)
    /// </summary>
    public string? FirstName { get; set; }

    /// <summary>
    /// BusinessId (in Core microservice)
    /// </summary>
    public int? BusinessId { get; set; }

    /// <summary>
    /// BusinessMemberId (in Core microservice)
    /// </summary>
    public int? BusinessMemberId { get; set; }

    /// <summary>
    /// Chat state data (for example, for storing the current state of the chat in a state machine)
    /// (JSON owned property)
    /// </summary>
    public PlatformBotChatState State { get; set; }


    public PlatformBotChat()
    {
    }

    public PlatformBotChat(long baleUserId, long chatId, string mobileNumber, string? userName = default, string? firstName = default)
    {
        CreatedAt = DateTime.UtcNow;
        BaleUserId = baleUserId;
        ChatId = chatId;
        MobileNumber = mobileNumber;
        UserName = userName;
        FirstName = firstName;
        State = new();
    }
}


/// (JSON owned property)
public class PlatformBotChatState
{
    public FileUploadPlatformBotChatState? FileUpload { get; set; }
}


public class FileUploadPlatformBotChatState
{
    /// <summary>
    /// ID of the message that contains the file (in Bale)
    /// </summary>
    public int MessageId { get; set; }
    public int ConfirmMessageId { get; set; }

    /// <summary>
    /// ID of the file that is being uploaded (in Bale)
    /// </summary>
    public string FileId { get; set; }
    public string MimeType { get; set; }
    public string? FileName { get; set; }
}

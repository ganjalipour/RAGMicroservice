namespace VatanAI.Shared.Events.Integrations.Bale;

public class UserStartedBalePlatformBotEvent()
{
    public long? ChatId { get; set; }
    public string? BaleUserName { get; set; }
    public string? BaleUserFirstName { get; set; }
    public string? BaleUserLastName { get; set; }
}

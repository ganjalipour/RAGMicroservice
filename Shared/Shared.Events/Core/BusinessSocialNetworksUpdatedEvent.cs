namespace VatanAI.Shared.Events.Core;

public class BusinessSocialNetworksUpdatedEvent
{
    public int BusinessId { get; set; }
    public string? Instagram { get; set; }
    public string? YouTube { get; set; }
    public string? LinkedIn { get; set; }
    public string? X { get; set; } // Twitter
    public string? TelegramSupport { get; set; }
    public string? TelegramChannel { get; set; }
    public string? WhatsAppChannel { get; set; }
    public string? WhatsAppSupport { get; set; }
    public string? BaleChannel { get; set; }
    public string? BaleSupport { get; set; }

    public BusinessSocialNetworksUpdatedEvent(int businessId)
    {
        BusinessId = businessId;
    }
}

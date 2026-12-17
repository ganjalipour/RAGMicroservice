namespace VatanAI.Shared.Events.Core;

public class BusinessContactsUpdatedEvent
{
    public int BusinessId { get; set; }

    public string? PrimaryPhone { get; set; }
    public string? SecondaryPhone { get; set; }
    public string? MobileNumber { get; set; }
    public string? Email { get; set; }
    public string? Website { get; set; }

    public BusinessContactsUpdatedEvent(int businessId)
    {
        BusinessId = businessId;
    }
}

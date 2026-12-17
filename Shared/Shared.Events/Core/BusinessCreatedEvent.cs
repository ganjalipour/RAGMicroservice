namespace VatanAI.Shared.Events.Core;

public class BusinessCreatedEvent
{
    public int BusinessId { get; set; }
    public int OwnerUserId { get; set; }
    public string? MobileNumber { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }

    public BusinessCreatedEvent(int businessId, int ownerUserId, string? mobileNumber, string? firstName, string? lastName)
    {
        OwnerUserId = ownerUserId;
        BusinessId = businessId;
        MobileNumber = mobileNumber;
        FirstName = firstName;
        LastName = lastName;
    }

}

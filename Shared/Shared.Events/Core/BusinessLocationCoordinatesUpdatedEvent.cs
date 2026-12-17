namespace VatanAI.Shared.Events.Core;

public class BusinessLocationCoordinatesUpdatedEvent
{
    public int BusinessId { get; set; }
    public double Longitude { get; set; }
    public double Latitude { get; set; }

    public BusinessLocationCoordinatesUpdatedEvent(int businessId, double longitude, double latitude)
    {
        BusinessId = businessId;
        Longitude = longitude;
        Latitude = latitude;
    }
}

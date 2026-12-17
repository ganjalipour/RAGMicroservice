namespace VatanAI.Shared.Events.Core;

public class BusinessLocationUpdatedEvent
{
    /// <summary>
    /// business id
    /// </summary>
    public int Id { get; set; }
    public string Address { get; set; }

}

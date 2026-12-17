namespace VatanAI.Shared.Events.Core;

public class BusinessBasicInfoUpdatedEvent()
{
    /// <summary>
    /// Business Id
    /// </summary>
    public int Id { get; set; }


    public string Name { get; set; }
    public string Headline { get; set; }

    [Obsolete("Dont use it. Will be removed!")]
    public string Description { get; set; }
}

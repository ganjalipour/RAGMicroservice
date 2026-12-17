using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;

namespace VatanAI.Shared.Events.Core;

public class BusinessDataItemUpdatedEvent
{
    public int BusinessId { get; set; }
    public string Value { get; set; }
    public BusinessDataItemType Type { get; set; }


    public BusinessDataItemUpdatedEvent(int businessId, BusinessDataItemType type, string value)
    {
        BusinessId = businessId;
        Type = type;
        Value = value;
    }

}

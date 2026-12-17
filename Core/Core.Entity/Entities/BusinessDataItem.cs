using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;
namespace VatanAI.Core.Entity.Entities;

/// <summary>
/// BusinessDataItem    
/// </summary>
public class BusinessDataItem : AppEntity
{
    public int BusinessId { get; set; }
    public BusinessDataItemType Type { get; set; }
    public string? Value { get; set; }

    public Business Business { get; set; }

    public BusinessDataItem()
    {
    }

    public BusinessDataItem(int businessId, BusinessDataItemType type, string? value = null)
    {
        BusinessId = businessId;
        Type = type;
        Value = value;
    }
}


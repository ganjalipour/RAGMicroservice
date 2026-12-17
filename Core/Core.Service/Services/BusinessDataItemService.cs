using VatanAI.Core.Service.Models;
using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;

namespace VatanAI.Core.Service.Services;

[AutoRegister]
public class BusinessDataItemService(IServiceProvider serviceProvider) : CoreServiceBase<BusinessDataItem>(serviceProvider)
{
    public async Task<BusinessDataItem?> GetBusinessDataItemAsync(int businessId, BusinessDataItemType type)
    {
        return await DbSet.SingleOrDefaultAsync(x => x.BusinessId == businessId && x.Type == type);
    }

    public async Task UpdateDataItemAsync(int businessId, BusinessDataItemUpdateModel model)
    {
        BusinessDataItemType[] allowedDataItems = [
            BusinessDataItemType.DeliveryPolicy,
            BusinessDataItemType.CancellationPolicy,
            BusinessDataItemType.PrivacyPolicy,
            BusinessDataItemType.TermsAndConditions,
            BusinessDataItemType.About,
            BusinessDataItemType.Products,
            BusinessDataItemType.Services,
        ];

        if (!allowedDataItems.Contains(model.Type))
        {
            throw new BusinessException("Update is not allowed");
        }

        var dataItem = await DbContext.BusinessDataItems.SingleOrDefaultAsync(x => x.BusinessId == businessId && x.Type == model.Type);
        if (dataItem == null)
        {
            dataItem = new(businessId, model.Type);
            DbContext.BusinessDataItems.Add(dataItem);
        }

        dataItem.Value = model.Value;
        await DbContext.SaveChangesAsync();

        // Publish event
        var message = new BusinessDataItemUpdatedEvent(businessId, model.Type, model.Value);
        await PublishEndpoint.Publish(message);
    }
}

using VatanAI.Core.Service.Models;
namespace VatanAI.Core.Service.Services;

[AutoRegister]
public class SubscriptionService : CoreServiceBase<Subscription>
{
    public SubscriptionService(IServiceProvider serviceProvider) : base(serviceProvider)
    {
    }

    public async Task<Subscription> UpdateSubscriptionAsync(SubscriptionUpdateModel model)
    {
        var subscription = DbContext.Subscriptions.Single(x => x.Id == model.Id);

        //var plan = await DbContext.Plans.SingleAsync(x => x.Key == model.PlanKey);
        Mapper.Map(model, subscription);
        await DbContext.SaveChangesAsync();

        return subscription;
    }
    public async Task<Subscription> GetSubscriptionAsync(int businessId)
    {
        var subscription = DbContext.Subscriptions.SingleOrDefault(x => x.BusinessId == businessId);
        return subscription;
    }
}
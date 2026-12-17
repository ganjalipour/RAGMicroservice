using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;
using VatanAI.Shared.Common.VatanAIApplication.Service;
using VatanAI.Shared.Events.Integrations.AI2;
using VatanAI.Shared.Grpc.Core.Subscription;
namespace VatanAI.Integration.AI2.Service;

/// <summary>
/// AI integration setup service
/// </summary>
[AutoRegister]
public class SetupService : AppServiceBase<BusinessAIConfiguration, AI2DbContext>
{
    private readonly SubscriptionGrpcService.SubscriptionGrpcServiceClient subscriptionGrpcService;

    public SetupService(IServiceProvider serviceProvider, SubscriptionGrpcService.SubscriptionGrpcServiceClient subscriptionGrpcService) : base(serviceProvider)
    {
        this.subscriptionGrpcService = subscriptionGrpcService;
    }

    public async Task SetupAsync(int businessId)
    {
        var defaultTextModel = await DbContext.TextAiModels.SingleOrDefaultAsync(x => x.Name == "gpt-4.1-mini");
        if (defaultTextModel == null)
        {
            throw new BusinessException("عملیات نامعتبر است.");
        }

        await CheckSubscriptionAsync(businessId);
        var config = await DbContext.BusinessAIConfigurations.SingleOrDefaultAsync(x => x.BusinessId == businessId);
        if (config != null)
        {
            // $"Configuration already exists for the business ID {businessId}."
            throw new BusinessException();
        }

        config = new BusinessAIConfiguration(businessId, defaultTextModel.Id);
        DbContext.BusinessAIConfigurations.Add(config);
        await DbContext.SaveChangesAsync();

        // Publish event
        var message = new AISetupDoneEvent(businessId);
        await PublishEndpoint.Publish(message);
    }

    private async Task CheckSubscriptionAsync(int businessId)
    {
        var subscription = await subscriptionGrpcService.GetSubscriptionAsync(new() { BusinessId = businessId });
        var planKey = (PlanKey)subscription.PlanKey;
        if (planKey == PlanKey.Free)
        {
            // امکان استفاده از هوش مصنوعی برای اشتراک رایگان وجود ندارد
            throw new BusinessException();
        }

        if (subscription.IsExpired)
        {
            throw new BusinessException("اشتراک شما منقضی شده است. ابتدا اشتراک خود را تمدید فرمایید.");
        }
    }
}

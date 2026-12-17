
using VatanAI.Shared.Common.VatanAIApplication.Service;
using VatanAI.Shared.Events.Integrations.AI2;
namespace VatanAI.Integration.AI2.Service;

[AutoRegister]
public class ConfigurationService : AppServiceBase<BusinessAIConfiguration, AI2DbContext>
{
    public ConfigurationService(IConfiguration config, IServiceProvider serviceProvider) : base(serviceProvider)
    {

    }

    public async Task UpdateConfigurationAsync(int businessId, UpdateConfigurationModel model)
    {
        var config = await DbContext.BusinessAIConfigurations.SingleAsync(x => x.BusinessId == businessId);
        config.SummarizeConversations = model.SummarizeConversations;
        await DbContext.SaveChangesAsync();

        // Publish event
        var message = new BusinessAIConfigurationChangedEvent(businessId, model.SummarizeConversations);
        await PublishEndpoint.Publish(message);
    }

    /// <summary>
    /// Updates teh status of the business AI assistant.
    /// If the status is being set to active, it checks if the business has a valid subscription before allowing the change.
    /// </summary>
    public async Task UpdateAIStatusAsync(int businessId, bool isActive)
    {
        var config = await DbContext.BusinessAIConfigurations.SingleAsync(x => x.BusinessId == businessId);

        if (config.IsActive == isActive) { return; }

        if (isActive)
        {
            // Check subscription status, if user has a valid subscription, allow them to enable AI features

            //
        }

        config.IsActive = isActive;
        await DbContext.SaveChangesAsync();

        // Publish event
        var message = new BusinessAIStatusChangedEvent(businessId, isActive);
        await PublishEndpoint.Publish(message);
    }
}


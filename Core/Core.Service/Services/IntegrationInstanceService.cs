using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;

namespace VatanAI.Core.Service.Services;

/// <summary>
/// Interface for IntegrationInstance service operations.
/// Note: Each business has at most ONE instance per IntegrationKey.
/// </summary>
public interface IIntegrationInstanceService
{
    Task<IntegrationInstance> CreateInstanceAsync(int businessId, IntegrationKey integrationKey, string configuration);
    Task<IntegrationInstance?> GetInstanceAsync(int businessId, IntegrationKey integrationKey, CancellationToken ct = default);
    Task<IntegrationInstance> EnableInstanceAsync(int businessId, IntegrationKey integrationKey);
    Task<IntegrationInstance> DisableInstanceAsync(int businessId, IntegrationKey integrationKey);
    Task<IntegrationInstance> UpdateConfigurationAsync(int businessId, IntegrationKey integrationKey, string configuration, CancellationToken ct = default);
}

[AutoRegister]
public class IntegrationInstanceService(IServiceProvider serviceProvider) : CoreServiceBase<IntegrationInstance>(serviceProvider), IIntegrationInstanceService
{
    public async Task<IntegrationInstance> CreateInstanceAsync(int businessId, IntegrationKey integrationKey, string configuration)
    {
        // Each business can have only ONE instance per integration type
        var existing = await DbContext.IntegrationInstances
            .FirstOrDefaultAsync(x => x.BusinessId == businessId && x.IntegrationKey == integrationKey);

        if (existing != null)
            throw new BusinessException("Integration instance already exists for this business");

        var integration = await DbContext.Integrations.SingleAsync(x => x.Key == integrationKey);
        var instance = new IntegrationInstance(businessId, integration, configuration);

        // Extract indexed fields from configuration for fast lookups
        //ExtractIndexedFields(instance, configuration);

        DbContext.IntegrationInstances.Add(instance);
        await DbContext.SaveChangesAsync();

        return instance;
    }

    public Task<IntegrationInstance?> GetInstanceAsync(int businessId, IntegrationKey integrationKey, CancellationToken ct = default) =>
        DbContext.IntegrationInstances
            .FirstOrDefaultAsync(x => x.BusinessId == businessId && x.IntegrationKey == integrationKey, ct);

    public async Task<IntegrationInstance> EnableInstanceAsync(int businessId, IntegrationKey integrationKey)
    {
        var instance = await GetInstanceOrThrowAsync(businessId, integrationKey);
        instance.IsActive = true;
        //ExtractIndexedFields(instance, instance.Data);
        await DbContext.SaveChangesAsync();
        return instance;
    }

    public async Task<IntegrationInstance> DisableInstanceAsync(int businessId, IntegrationKey integrationKey)
    {
        var instance = await GetInstanceOrThrowAsync(businessId, integrationKey);
        instance.IsActive = false;
        await DbContext.SaveChangesAsync();
        return instance;
    }

    public async Task<IntegrationInstance> UpdateConfigurationAsync(int businessId, IntegrationKey integrationKey, string configuration, CancellationToken ct = default)
    {
        var instance = await GetInstanceOrThrowAsync(businessId, integrationKey, ct);
        instance.Data = configuration;

        // Re-extract indexed fields when configuration changes
        //ExtractIndexedFields(instance, configuration);

        await DbContext.SaveChangesAsync(ct);
        return instance;
    }



    #region Helpers

    private async Task<IntegrationInstance> GetInstanceOrThrowAsync(int businessId, IntegrationKey integrationKey, CancellationToken ct = default)
    {
        return await DbContext.IntegrationInstances
            .FirstOrDefaultAsync(x => x.BusinessId == businessId && x.IntegrationKey == integrationKey, ct)
            ?? throw new BusinessException($"Integration instance not found for business {businessId}");
    }



    /// <summary>
    /// Normalize phone number to E.164 format for consistent lookups.
    /// </summary>
    private static string? NormalizePhoneNumber(string? phone)
    {
        if (string.IsNullOrWhiteSpace(phone))
            return null;

        var hasPlus = phone.StartsWith('+');
        var digits = new string(phone.Where(char.IsDigit).ToArray());

        if (string.IsNullOrEmpty(digits))
            return null;

        return hasPlus ? "+" + digits : digits;
    }

    #endregion
}

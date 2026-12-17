using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;

namespace VatanAI.Core.Service.Services;

[AutoRegister]
public class ConfigurationService : CoreServiceBase<SystemConfiguration>
{
    public ConfigurationService(IServiceProvider serviceProvider) : base(serviceProvider)
    {
    }

    public async Task<T?> GetValueAsync<T>(ConfigurationKey key) where T : class
    {
        var config = await DbContext.SystemConfigurations.SingleAsync(x => x.Key == key);
        return config.ReadAs<T>();
    }

    public async Task UpdateValueAsync<T>(ConfigurationKey key, T value)
    {
        var config = await DbContext.SystemConfigurations.SingleAsync(x => x.Key == key);
        config.Set(value);
        await DbContext.SaveChangesAsync();
    }
}

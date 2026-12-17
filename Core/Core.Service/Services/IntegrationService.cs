namespace VatanAI.Core.Service.Services;

[AutoRegister]
public class IntegrationService(IServiceProvider serviceProvider) : CoreServiceBase<Integration>(serviceProvider)
{
    public async Task UpdateIntegrationInstanceCountersAsync()
    {
        var groups = await DbContext.IntegrationInstances
            .GroupBy(x => x.IntegrationId)
            .Select(group => new { IntegrationId = group.Key, InstanceCount = group.Count() })
            .ToListAsync();

        foreach (var group in groups)
        {
            var intgration = DbContext.Integrations.Find(group.IntegrationId)!;
            intgration.InstanceCount = group.InstanceCount;
        }

        await DbContext.SaveChangesAsync();
    }
}

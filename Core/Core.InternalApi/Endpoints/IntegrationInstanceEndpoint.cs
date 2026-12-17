using System.Text.Json;
using VatanAI.Core.Service.Services;
using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;
using VatanAI.Shared.Grpc.Core;
namespace VatanAI.Core.InternalApi.Endpoints;

public class IntegrationInstanceEndpoint(
    CoreDbContext dbContext,
    IMapper mapper,
    IntegrationInstanceService integrationInstanceService,
    ILogger<IntegrationInstanceEndpoint> logger) : IntegrationInstance.IntegrationInstanceBase
{
    public override async Task<GetInstanceReply> GetInstance(GetInstanceRequest request, ServerCallContext context)
    {
        logger.LogInformation("GetInstance called for BusinessId={BusinessId}, IntegrationKey={IntegrationKey}",
            request.BusinessId, request.IntegrationKey);

        // Parse the business ID
        if (!int.TryParse(request.BusinessId, out var businessId))
        {
            logger.LogWarning("Invalid BusinessId: {BusinessId}", request.BusinessId);
            throw new RpcException(new Status(StatusCode.InvalidArgument, $"Invalid BusinessId: {request.BusinessId}"));
        }

        // Parse the integration key
        if (!Enum.TryParse<IntegrationKey>(request.IntegrationKey, ignoreCase: true, out var integrationKey))
        {
            logger.LogWarning("Invalid IntegrationKey: {IntegrationKey}", request.IntegrationKey);
            throw new RpcException(new Status(StatusCode.InvalidArgument, $"Invalid IntegrationKey: {request.IntegrationKey}"));
        }

        // Get system-level Integration config (contains API keys and defaults)
        var integration = await dbContext.Integrations
            .FirstOrDefaultAsync(i => i.Key == integrationKey && i.Enabled);

        if (integration is null)
        {
            logger.LogWarning("Integration not found or disabled for IntegrationKey={IntegrationKey}",
                request.IntegrationKey);
            throw new RpcException(new Status(StatusCode.NotFound,
                $"Integration not found or disabled for IntegrationKey={request.IntegrationKey}"));
        }

        // Query the database for the integration instance (per-business config)
        var instance = await dbContext.IntegrationInstances
            .FirstOrDefaultAsync(i =>
                i.BusinessId == businessId &&
                i.IntegrationKey == integrationKey &&
                i.IsActive);

        // If no per-business instance, use system-level Integration.Configuration only
        if (instance is null)
        {
            logger.LogInformation("Using system-level Integration config for BusinessId={BusinessId}, IntegrationKey={IntegrationKey}",
                request.BusinessId, request.IntegrationKey);

            return new GetInstanceReply
            {
                BusinessId = businessId.ToString(),
                IntegrationKey = integrationKey.ToString(),
                Name = integration.EnglishName ?? string.Empty,
                Configuration = integration.Configuration ?? "{}"
            };
        }

        // Merge system-level config with business-specific config
        // Business config overrides system config for matching keys
        var mergedConfig = MergeConfigurations(integration.Configuration, instance.Data);

        logger.LogInformation("Found IntegrationInstance Id={Id} for BusinessId={BusinessId}, IntegrationKey={IntegrationKey} (merged with system config)",
            instance.Id, request.BusinessId, request.IntegrationKey);

        return new GetInstanceReply
        {
            BusinessId = instance.BusinessId.ToString(),
            IntegrationKey = instance.IntegrationKey.ToString(),
            Name = integration.EnglishName ?? string.Empty,
            Configuration = mergedConfig
        };
    }

    /// <summary>
    /// Merges system-level configuration with business-specific configuration.
    /// Business config values override system config values for matching keys.
    /// </summary>
    private static string MergeConfigurations(string? systemConfig, string? businessConfig)
    {
        if (string.IsNullOrEmpty(systemConfig))
            return businessConfig ?? "{}";

        if (string.IsNullOrEmpty(businessConfig))
            return systemConfig;

        try
        {
            var systemDict = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(systemConfig)
                ?? new Dictionary<string, JsonElement>();
            var businessDict = JsonSerializer.Deserialize<Dictionary<string, JsonElement>>(businessConfig)
                ?? new Dictionary<string, JsonElement>();

            // Merge: business config overrides system config
            foreach (var kvp in businessDict)
            {
                systemDict[kvp.Key] = kvp.Value;
            }

            return JsonSerializer.Serialize(systemDict);
        }
        catch (JsonException)
        {
            // If parsing fails, prefer business config
            return businessConfig ?? systemConfig ?? "{}";
        }
    }

    public override async Task<CreateInstanceReply> CreateInstance(CreateInstanceRequest request, ServerCallContext context)
    {
        logger.LogInformation("CreateInstance called for BusinessId={BusinessId}, IntegrationKey={IntegrationKey}",
            request.BusinessId, request.IntegrationKey);

        var instance = await integrationInstanceService.CreateInstanceAsync(
            request.BusinessId,
            (IntegrationKey)request.IntegrationKey,
            request.Configuration);

        return new CreateInstanceReply { Id = instance.Id };
    }


}


using VatanAI.Shared.Common.Integrations;
using VatanAI.Shared.Grpc.Core;

namespace VatanAI.Integration.Telegram.Common;

/// <summary>
/// Service for fetching per-business Telegram integration configurations from Core.
/// </summary>
public interface ITelegramConfigService
{
    /// <summary>
    /// Get the Telegram configuration for a specific business.
    /// </summary>
    Task<TelegramIntegrationConfig?> GetConfigAsync(int businessId, CancellationToken ct = default);

    /// <summary>
    /// Get the AI configuration for a specific business.
    /// Used to determine multimodal processing mode.
    /// </summary>
    Task<AIIntegrationConfig?> GetAIConfigAsync(int businessId, CancellationToken ct = default);

    /// <summary>
    /// Get the resolved multimodal mode for a business, considering channel overrides.
    /// Returns Auto as default if not configured.
    /// </summary>
    Task<MultimodalMode> GetMultimodalModeAsync(int businessId, string? channel = null, CancellationToken ct = default);
}

public class TelegramConfigService(
    IntegrationInstance.IntegrationInstanceClient client,
    ILogger<TelegramConfigService> logger) : ITelegramConfigService
{
    public async Task<TelegramIntegrationConfig?> GetConfigAsync(int businessId, CancellationToken ct = default)
    {
        try
        {
            var request = new GetInstanceRequest
            {
                BusinessId = businessId.ToString(),
                IntegrationKey = "Telegram"
            };

            var reply = await client.GetInstanceAsync(request, cancellationToken: ct);

            var config = IntegrationConfigBase.Deserialize<TelegramIntegrationConfig>(reply.Configuration);

            if (config == null)
            {
                logger.LogWarning("Failed to parse Telegram configuration for BusinessId={BusinessId}", businessId);
            }

            return config;
        }
        catch (Grpc.Core.RpcException ex) when (ex.StatusCode == Grpc.Core.StatusCode.NotFound)
        {
            logger.LogWarning("Telegram IntegrationInstance not found for BusinessId={BusinessId}", businessId);
            return null;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error fetching Telegram config for BusinessId={BusinessId}", businessId);
            return null;
        }
    }

    public async Task<AIIntegrationConfig?> GetAIConfigAsync(int businessId, CancellationToken ct = default)
    {
        try
        {
            var request = new GetInstanceRequest
            {
                BusinessId = businessId.ToString(),
                IntegrationKey = "AI"
            };

            var reply = await client.GetInstanceAsync(request, cancellationToken: ct);

            var config = IntegrationConfigBase.Deserialize<AIIntegrationConfig>(reply.Configuration);

            if (config == null)
            {
                logger.LogWarning("Failed to parse AI configuration for BusinessId={BusinessId}", businessId);
            }

            return config;
        }
        catch (Grpc.Core.RpcException ex) when (ex.StatusCode == Grpc.Core.StatusCode.NotFound)
        {
            logger.LogWarning("AI IntegrationInstance not found for BusinessId={BusinessId}", businessId);
            return null;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error fetching AI config for BusinessId={BusinessId}", businessId);
            return null;
        }
    }

    public async Task<MultimodalMode> GetMultimodalModeAsync(int businessId, string? channel = null, CancellationToken ct = default)
    {
        var aiConfig = await GetAIConfigAsync(businessId, ct);
        if (aiConfig == null)
        {
            // Default: Auto mode for best customer experience
            return MultimodalMode.Auto;
        }

        var resolved = aiConfig.ResolveForChannel(channel);
        logger.LogDebug(
            "Resolved MultimodalMode for BusinessId={BusinessId}, Channel={Channel}: {Mode}",
            businessId, channel ?? "default", resolved.MultimodalMode);

        return resolved.MultimodalMode;
    }
}
using Microsoft.Extensions.Caching.Memory;
using VatanAI.Integration.WhatsApp.Models;
using VatanAI.Shared.Common.Integrations;
using VatanAI.Shared.Grpc.Core;

namespace VatanAI.Integration.WhatsApp.Services;

/// <summary>
/// Service for fetching per-business WhatsApp integration configurations from Core.
/// </summary>
public interface IWhatsAppConfigService
{
    /// <summary>
    /// Get the WhatsApp configuration for a specific business.
    /// </summary>
    Task<WhatsAppBusinessConfig?> GetConfigAsync(int businessId, CancellationToken ct = default);

    /// <summary>
    /// Get the WhatsApp configuration by phone number ID (for global webhook routing).
    /// </summary>
    Task<WhatsAppBusinessConfig?> GetConfigByPhoneNumberIdAsync(string phoneNumberId, CancellationToken ct = default);

    /// <summary>
    /// Get the AI configuration for a specific business.
    /// </summary>
    Task<AIIntegrationConfig?> GetAIConfigAsync(int businessId, CancellationToken ct = default);

    /// <summary>
    /// Check if AI is enabled for a business.
    /// </summary>
    Task<bool> IsAIEnabledAsync(int businessId, CancellationToken ct = default);

    /// <summary>
    /// Get the resolved multimodal mode for a business.
    /// </summary>
    Task<MultimodalMode> GetMultimodalModeAsync(int businessId, CancellationToken ct = default);

    /// <summary>
    /// Invalidate cached configuration for a business.
    /// </summary>
    void InvalidateCache(int businessId);
}

public class WhatsAppConfigService : IWhatsAppConfigService
{
    private readonly IntegrationInstance.IntegrationInstanceClient _client;
    private readonly IMemoryCache _cache;
    private readonly ILogger<WhatsAppConfigService> _logger;

    private static readonly TimeSpan CacheDuration = TimeSpan.FromMinutes(5);
    /// <summary>Maps business id → phone number id for <see cref="InvalidateCache"/>.</summary>
    private const string BusinessPhoneCacheKeyPrefix = "whatsapp_biz_phone_";
    private const string PhoneNumberCacheKeyPrefix = "whatsapp_phone_";

    public WhatsAppConfigService(
        IntegrationInstance.IntegrationInstanceClient client,
        IMemoryCache cache,
        ILogger<WhatsAppConfigService> logger)
    {
        _client = client;
        _cache = cache;
        _logger = logger;
    }

    public async Task<WhatsAppBusinessConfig?> GetConfigAsync(int businessId, CancellationToken ct = default)
    {
        try
        {
            // Always load WhatsApp JSON from Core (no full-config memory cache). Otherwise
            // enableAI / tokens stay stale for CacheDuration after DB updates.
            var whatsAppRequest = new GetInstanceRequest
            {
                BusinessId = businessId.ToString(),
                IntegrationKey = "WhatsApp"
            };

            var whatsAppReply = await _client.GetInstanceAsync(whatsAppRequest, cancellationToken: ct);
            var whatsAppConfig = IntegrationConfigBase.Deserialize<WhatsAppIntegrationConfig>(whatsAppReply.Configuration);

            if (whatsAppConfig == null || string.IsNullOrEmpty(whatsAppConfig.PhoneNumberId))
            {
                _logger.LogWarning("WhatsApp not configured for BusinessId={BusinessId}", businessId);
                return null;
            }

            var aiIntegrationReady = await IsAIEnabledInternalAsync(businessId, ct);

            var businessName = whatsAppReply.Name;

            var config = new WhatsAppBusinessConfig
            {
                BusinessId = businessId,
                PhoneNumberId = whatsAppConfig.PhoneNumberId,
                AccessToken = whatsAppConfig.AccessToken ?? string.Empty,
                VerifyToken = whatsAppConfig.VerifyToken ?? string.Empty,
                WhatsappBusinessAccountId = whatsAppConfig.WhatsappBusinessAccountId,
                EnableAI = whatsAppConfig.EnableAI,
                AiEnabled = whatsAppConfig.EnableAI && aiIntegrationReady,
                BusinessName = businessName
            };

            if (!config.AiEnabled)
            {
                _logger.LogWarning(
                    "WhatsApp will not use AI for BusinessId={BusinessId}: enableAI in WhatsApp JSON={EnableAI}, Core AI integration OK={AiIntegrationOk}",
                    businessId,
                    whatsAppConfig.EnableAI,
                    aiIntegrationReady);
            }

            // Phone number id → business id for global webhook fallback (still cached)
            var phoneKey = $"{PhoneNumberCacheKeyPrefix}{config.PhoneNumberId}";
            _cache.Set(phoneKey, businessId, CacheDuration);
            _cache.Set($"{BusinessPhoneCacheKeyPrefix}{businessId}", config.PhoneNumberId, CacheDuration);

            return config;
        }
        catch (Grpc.Core.RpcException ex) when (ex.StatusCode == Grpc.Core.StatusCode.NotFound)
        {
            _logger.LogWarning("WhatsApp IntegrationInstance not found for BusinessId={BusinessId}", businessId);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching WhatsApp config for BusinessId={BusinessId}", businessId);
            return null;
        }
    }

    public async Task<WhatsAppBusinessConfig?> GetConfigByPhoneNumberIdAsync(string phoneNumberId, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(phoneNumberId))
            return null;

        var phoneKey = $"{PhoneNumberCacheKeyPrefix}{phoneNumberId}";

        if (_cache.TryGetValue(phoneKey, out int cachedBusinessId))
            return await GetConfigAsync(cachedBusinessId, ct);

        try
        {
            var reply = await _client.ResolveBusinessByWhatsAppPhoneNumberIdAsync(
                new ResolveBusinessByWhatsAppPhoneNumberIdRequest { PhoneNumberId = phoneNumberId },
                cancellationToken: ct);

            if (!reply.Found || reply.BusinessId <= 0)
            {
                _logger.LogWarning(
                    "No WhatsApp integration instance for Meta phone_number_id (length={Len}). " +
                    "Ensure Core migration ran and IntegrationInstance has phoneNumberId in configuration.",
                    phoneNumberId.Length);
                return null;
            }

            return await GetConfigAsync(reply.BusinessId, ct);
        }
        catch (Grpc.Core.RpcException ex)
        {
            _logger.LogError(ex, "gRPC error resolving business by WhatsApp phone_number_id");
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

            var reply = await _client.GetInstanceAsync(request, cancellationToken: ct);
            var config = IntegrationConfigBase.Deserialize<AIIntegrationConfig>(reply.Configuration);

            if (config == null)
            {
                _logger.LogDebug("No AI configuration for BusinessId={BusinessId}", businessId);
            }

            return config;
        }
        catch (Grpc.Core.RpcException ex) when (ex.StatusCode == Grpc.Core.StatusCode.NotFound)
        {
            _logger.LogDebug("AI IntegrationInstance not found for BusinessId={BusinessId}", businessId);
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error fetching AI config for BusinessId={BusinessId}", businessId);
            return null;
        }
    }

    public async Task<bool> IsAIEnabledAsync(int businessId, CancellationToken ct = default)
    {
        var config = await GetConfigAsync(businessId, ct);
        return config?.AiEnabled ?? false;
    }

    public async Task<MultimodalMode> GetMultimodalModeAsync(int businessId, CancellationToken ct = default)
    {
        var aiConfig = await GetAIConfigAsync(businessId, ct);
        if (aiConfig == null)
        {
            return MultimodalMode.Auto;
        }

        var resolved = aiConfig.ResolveForChannel("whatsapp");
        _logger.LogDebug(
            "Resolved MultimodalMode for BusinessId={BusinessId}: {Mode}",
            businessId, resolved.MultimodalMode);

        return resolved.MultimodalMode;
    }

    public void InvalidateCache(int businessId)
    {
        var bizPhoneKey = $"{BusinessPhoneCacheKeyPrefix}{businessId}";
        if (_cache.TryGetValue(bizPhoneKey, out string? phoneNumberId) && !string.IsNullOrEmpty(phoneNumberId))
        {
            _cache.Remove($"{PhoneNumberCacheKeyPrefix}{phoneNumberId}");
        }

        _cache.Remove(bizPhoneKey);
        _logger.LogDebug("Invalidated WhatsApp phone lookup cache for BusinessId={BusinessId}", businessId);
    }

    private async Task<bool> IsAIEnabledInternalAsync(int businessId, CancellationToken ct)
    {
        try
        {
            var request = new GetInstanceRequest
            {
                BusinessId = businessId.ToString(),
                IntegrationKey = "AI"
            };

            var reply = await _client.GetInstanceAsync(request, cancellationToken: ct);

            if (string.IsNullOrWhiteSpace(reply.Configuration))
            {
                _logger.LogWarning(
                    "Core returned empty AI Configuration for BusinessId={BusinessId}",
                    businessId);
                return false;
            }

            var trimmed = reply.Configuration.Trim();
            if (trimmed is "{}" or "null")
            {
                _logger.LogWarning(
                    "Core AI Configuration is empty for BusinessId={BusinessId} (merged JSON is {{}} or null)",
                    businessId);
                return false;
            }

            var parsed = IntegrationConfigBase.Deserialize<AIIntegrationConfig>(reply.Configuration);
            if (parsed == null)
            {
                _logger.LogWarning(
                    "Core AI Configuration does not deserialize for BusinessId={BusinessId}",
                    businessId);
                return false;
            }

            return true;
        }
        catch (Grpc.Core.RpcException ex) when (ex.StatusCode == Grpc.Core.StatusCode.NotFound)
        {
            _logger.LogWarning(
                "No AI integration for BusinessId={BusinessId}: {Detail}. WhatsApp inbound messages will not use AI.",
                businessId,
                ex.Status.Detail);
            return false;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error checking AI status for BusinessId={BusinessId}", businessId);
            return false;
        }
    }
}

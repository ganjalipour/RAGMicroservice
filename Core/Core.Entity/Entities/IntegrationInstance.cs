using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;
namespace VatanAI.Core.Entity.Entities;

/// <summary>
/// Activated integration for a business.
/// </summary>
public class IntegrationInstance : AppEntity
{
    public int BusinessId { get; set; }
    public int IntegrationId { get; set; }

    /// <summary>
    /// Redundent/Cached for performance reasons (prevent DB joins)
    /// </summary>
    public IntegrationKey IntegrationKey { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// Any extra configuration needed for the integration. Stored as JSON string.
    /// </summary>
    public string Data { get; set; }

    public Business Business { get; set; } = null!;
    public Integration Integration { get; set; } = null!;

    public IntegrationInstance()
    {
    }

    public IntegrationInstance(Integration integration)
    {
        CreatedAt = DateTime.UtcNow;
        IsActive = true;

        Integration = integration;
        IntegrationKey = integration.Key;
        Data = "";
    }

    public IntegrationInstance(int businessId, Integration integration, string configuration)
    {
        CreatedAt = DateTime.UtcNow;
        IsActive = true;

        BusinessId = businessId;
        Integration = integration;
        IntegrationKey = integration.Key;
        Data = configuration;
    }
}
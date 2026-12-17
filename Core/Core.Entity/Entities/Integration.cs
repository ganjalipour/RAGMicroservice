using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;
namespace VatanAI.Core.Entity.Entities;

/// <summary>
/// A System integration available for businesses.
/// </summary>
public class Integration : AppEntity
{
    public string? EnglishName { get; set; }
    public string? PersianName { get; set; }
    public string Headline { get; set; }
    public string? Description { get; set; }
    public string? EnglishDescription { get; set; }
    public string? PersianDescription { get; set; }
    public IntegrationKey Key { get; set; }
    public int DisplayOrder { get; set; }

    /// <summary>
    /// Is the integration enabled system-wide?
    /// </summary>
    public bool Enabled { get; set; }
    public string? Icon { get; set; }

    /// <summary>
    /// Default JSON configurations for the integration.
    /// </summary>
    public string? Configuration { get; set; }

    /// <summary>
    /// The number of instances of this integration (A cached value)
    /// We should implement a mechanism for updating this value automaticaly.
    /// </summary>
    public int InstanceCount { get; set; }

    public ICollection<IntegrationInstance> IntegrationInstances { get; set; } = new List<IntegrationInstance>();
}
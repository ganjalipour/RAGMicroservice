namespace VatanAI.Integrations.Commerce.Entity.Entities;

/// <summary>
/// Service Category
/// </summary>
public class ServiceCategory : AppEntity
{
    public string? Description { get; set; }

    /// <summary>
    /// en-US name
    /// </summary>
    public string Name { get; set; }
    public int? ParentId { get; set; }

    /// <summary>
    /// Bootstrap Icon name
    /// </summary>
    public string? Icon { get; set; }

    /// <summary>
    /// Url slug
    /// </summary>
    public string Slug { get; init; }

    public ServiceCategory? Parent { get; init; }
    public ICollection<ServiceCategory> Children { get; set; } = new List<ServiceCategory>();
    public IEnumerable<Service> Services { get; set; }
}
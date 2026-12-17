namespace VatanAI.Core.Entity.Entities;

/// <summary>
/// Business Category
/// </summary>
public class Category : AppEntity
{
    public string? EnglishName { get; set; }
    public string? PersianName { get; set; }

    /// <summary>
    /// Icon name
    /// </summary>
    public string? Icon { get; set; }

    public ICollection<Business> Businesses { get; set; } = new List<Business>();
}
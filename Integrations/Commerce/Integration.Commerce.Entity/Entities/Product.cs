using VatanAI.Shared.Common.VatanAIApplication.Enums.Integrations;

namespace VatanAI.Integrations.Commerce.Entity.Entities;

/// <summary>
/// Product
/// </summary>
public class Product : AppEntity
{
    public int BusinessId { get; set; }
    public int? CurrencyId { get; set; }
    public int? ServiceCategoryId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public int Order { get; set; }
    public decimal Price { get; set; }
    public ServicePriceType PriceType { get; set; }
    public TimeSpan Duration { get; set; }

    //public Business Business { get; set; }
    //public Currency? Currency { get; set; }
    public ServiceCategory? ServiceCategory { get; set; }

    public Product()
    {
    }

    public Product(string name) : this()
    {
        Name = name;
    }
}
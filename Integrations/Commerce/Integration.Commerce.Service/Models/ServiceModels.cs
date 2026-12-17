using VatanAI.Shared.Common.VatanAIApplication.Enums.Integrations;

namespace VatanAI.Integrations.Commerce.Service.Models;

public class ServiceCreateModel
{
    public int? CurrencyId { get; set; }
    public int? ServiceCategoryId { get; set; }

    [MaxLength(100)]
    public string Name { get; set; }

    [MaxLength(200)]
    public string Description { get; set; }
    public decimal Price { get; set; }
    public ServicePriceType PriceType { get; set; }
    public TimeSpan Duration { get; set; }
}


public class ServiceEditModel
{
    public int Id { get; set; }
    public int? CurrencyId { get; set; }
    public int? ServiceCategoryId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public ServicePriceType PriceType { get; set; }
    public TimeSpan Duration { get; set; }
}


using VatanAI.Shared.Common.VatanAIApplication.Enums.Integrations;

namespace VatanAI.Integrations.Commerce.PublicApi.Dto;

public class ServiceDto
{
    public int Id { get; set; }
    public int? CurrencyId { get; set; }
    public int? ServiceCategoryId { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public decimal Price { get; set; }
    public ServicePriceType PriceType { get; set; }
    public TimeSpan Duration { get; set; }
    //public CurrencyDto? Currency { get; set; }
    public ServiceCategoryDto? ServiceCategory { get; set; }
}


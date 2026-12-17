namespace VatanAI.Integrations.Commerce.PublicApi.Dto;

public class ServiceCategoryDto
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Slug { get; init; }
    public string? Icon { get; set; }
    public ICollection<ServiceCategoryDto> Children { get; set; }
}

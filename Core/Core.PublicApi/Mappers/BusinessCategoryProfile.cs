namespace VatanAI.Core.PublicApi.Mappers;

public class BusinessCategoryProfile : Profile
{
    public BusinessCategoryProfile()
    {
        CreateMap<Category, BusinessCategoryDto>();
    }
}

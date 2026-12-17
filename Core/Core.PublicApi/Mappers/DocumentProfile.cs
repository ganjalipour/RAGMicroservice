namespace VatanAI.Core.PublicApi.Mappers;

public class DocumentProfile : Profile
{
    public DocumentProfile()
    {
        CreateMap<Document, DocumentDto>();
    }
}

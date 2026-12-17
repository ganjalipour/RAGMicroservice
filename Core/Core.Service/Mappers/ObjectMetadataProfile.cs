using VatanAI.Core.Service.Models;

namespace VatanAI.Core.Service.Mappers;

public class ObjectMetadataProfile : Profile
{
    public ObjectMetadataProfile()
    {
        // Model to Entity mappings
        CreateMap<EditBusinessAiDocumentModel, Document>();
        CreateMap<EditBusinessPublicDocumentModel, Document>();


        // Entity to Event mappings
        CreateMap<Document, BusinessPublicDocumentCreatedEvent>();
        CreateMap<Document, BusinessPublicDocumentUpdatedEvent>();
        CreateMap<Document, BusinessDocumentDeletedEvent>();

        CreateMap<Document, BusinessAiDocumentCreatedEvent>();
        CreateMap<Document, BusinessAiDocumentUpdatedEvent>();
        CreateMap<Document, BusinessAiDocumentDeletedEvent>();
    }
}


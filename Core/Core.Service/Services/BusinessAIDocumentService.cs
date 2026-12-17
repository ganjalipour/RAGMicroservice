using Dot0.ObjectStorage.S3;
using VatanAI.Core.Service.Models;

namespace VatanAI.Core.Service.Services;

/// <summary>
/// Manage business AI-only documents
/// </summary>
[AutoRegister]
public class BusinessAIDocumentService : CoreServiceBase<Document>
{
    public BusinessAIDocumentService(IServiceProvider serviceProvider)
        : base(serviceProvider)
    {
    }

    public async Task<Document> CreateDocumentAsync(int businessId, CreateBusinessAiDocumentModel model, CancellationToken cancellationToken)
    {
        var business = await DbContext.Businesses.SingleAsync(x => x.Id == businessId);

        // Check business plan and upload limitations
        // ...

        // Upload the file to the object store (private bucket)
        using var stream = model.File.OpenReadStream();
        var key = ObjectStorageService.GenerateObjectKey();

        await S3.PutObjectAsync(ObjectStorageService.PrivateBucket.Name, key, stream, model.File.ContentType, cancellationToken: cancellationToken);

        // Create the ObjectMetadata record
        var metadata = new Document(businessId, key)
        {
            MimeType = model.File.ContentType,
            //ContentType = ObjectContentType.File,
            //Title = model.Title,
            //IsAccessibleByAI = true,
            //Type = ObjectStorageItemType.BusinessPrivateAIKnowledgeBase
        };

        DbContext.Documents.Add(metadata);
        await DbContext.SaveChangesAsync();

        // Publish event
        var message = Mapper.Map<BusinessAiDocumentCreatedEvent>(metadata);
        await PublishEndpoint.Publish(message);

        return metadata;
    }


    public async Task<Document> EditDocumentAsync(int businessId, EditBusinessAiDocumentModel model)
    {
        var metadata = await DbContext.Documents.SingleAsync(x => x.BusinessId == businessId && x.Id == model.Id);
        Mapper.Map(model, metadata);
        await DbContext.SaveChangesAsync();

        // Publish event
        var message = Mapper.Map<BusinessAiDocumentUpdatedEvent>(metadata);
        await PublishEndpoint.Publish(message);

        return metadata;
    }

    public async Task<Document> DeleteDocumentAsync(int businessId, int objectMetadataId)
    {
        var metadata = await DbContext.Documents.SingleAsync(x => x.BusinessId == businessId && x.Id == objectMetadataId);

        await S3.DeleteObjectAsync(ObjectStorageService.PrivateBucket.Name, metadata.ObjectKey);
        await DbSet.Where(x => x.Id == metadata.Id).ExecuteDeleteAsync();
        await DbContext.SaveChangesAsync();

        // Publish event
        var message = Mapper.Map<BusinessAiDocumentDeletedEvent>(metadata);
        await PublishEndpoint.Publish(message);

        return metadata;
    }
}

namespace VatanAI.Core.Service.Services;

using SixLabors.ImageSharp;
using VatanAI.Core.Entity.Entities;
using VatanAI.Shared.Common.VatanAIApplication.Enums;

[AutoRegister]
public class BusinessDocumentService : CoreServiceBase<Document>
{
    //private readonly ImageStorageService _imageStorage;

    public BusinessDocumentService(IServiceProvider serviceProvider)
        : base(serviceProvider)
    {
        //_imageStorage = imageStorage;
    }

    //public async Task<DataResult<Document>> ReadBusinessDocumentsAsync(int businessId, DataRequest request)
    //{
    //    return await DbContext.Documents
    //        .Where(x => x.BusinessId == businessId)
    //        .ToDataResultAsync(request);
    //}

    public async Task<IEnumerable<Document>> ReadBusinessDocumentsAsync(int businessId, BusinessDocumentType? type)
    {
        var query = DbContext.Documents.Where(x => x.BusinessId == businessId);

        if(type.HasValue)
        {
            query = query.Where(x => x.Type == type.Value);
        }
        return await query.ToListAsync();
    }

    public async Task<Document> DeleteDocumentAsync(int businessId, int documentId)
    {
        var document = await DbContext.Documents.SingleAsync(x => x.BusinessId == businessId && x.Id == documentId);
        await DbSet.Where(x => x.Id == document.Id).ExecuteDeleteAsync();
        var os = Configuration.GetSection("Global:ObjectStorage");
        //var publicBucketName = os["PublicBucketName"];
        var privateBucketName = os["PrivateBucketName"];

        await S3.DeleteObjectAsync(privateBucketName, document.ObjectKey);

        // Publish event
        var message = Mapper.Map<BusinessDocumentDeletedEvent>(document);
        await PublishEndpoint.Publish(message);

        return document;
    }

    //public async Task<Document> CreateDocumentAsync(int businessId, CreateBusinessPublicDocumentModel model, CancellationToken cancellationToken)
    //{
    //    var business = await DbContext.Businesses.SingleAsync(x => x.Id == businessId);

    //    // Check business plan and upload limitations
    //    // ...

    //    // Upload the file to the object store (public bucket)
    //    using var stream = model.File.OpenReadStream();
    //    var key = ObjectStorageService.GenerateObjectKey();

    //    await S3.PutObjectAsync(ObjectStorageService.PublicBucket.Name, key, stream, model.File.ContentType, cancellationToken: cancellationToken);

    //    // Create the ObjectMetadata record
    //    var metadata = new Document(businessId, key)
    //    {
    //        MimeType = model.File.ContentType,
    //        //ContentType = ObjectContentType.File,
    //        //Title = model.Title,
    //        //Description = model.Description,
    //        //IsAccessibleByAI = model.IsAccessibleByAI,
    //        Type = BusinessDocumentType.BusinessGeneralDocument
    //    };

    //    DbContext.Documents.Add(metadata);
    //    await DbContext.SaveChangesAsync();

    //    // Publish event
    //    var message = Mapper.Map<BusinessPublicDocumentCreatedEvent>(metadata);
    //    await PublishEndpoint.Publish(message);

    //    return metadata;
    //}


    //public async Task<Document> EditDocumentAsync(int businessId, EditBusinessPublicDocumentModel model)
    //{
    //    var metadata = await DbContext.Documents.SingleAsync(x => x.BusinessId == businessId && x.Id == model.Id);
    //    Mapper.Map(model, metadata);
    //    await DbContext.SaveChangesAsync();

    //    // Publish event
    //    var message = Mapper.Map<BusinessPublicDocumentUpdatedEvent>(metadata);
    //    await PublishEndpoint.Publish(message);

    //    return metadata;
    //}



}



//using Microsoft.Extensions.Configuration;
//using
//.Common.Data.ResizeImage.DTOs;
//using Moneyon.Common.Data.ResizeImage.Services;

//namespace Moneyon.Fund.Domain.Services;

//[AutoRegister]
//public class DocumentService
//{
//	private readonly IUnitOfWork uw;
//	private readonly IMapper mapper;
//    private readonly IConfiguration _configuration;
//	private readonly ResizeImageService _resizeImageService;


//    public DocumentService(IUnitOfWork uw, IMapper mapper, IConfiguration configuration, ResizeImageService resizeImageService)
//    {
//        this.uw = uw;
//        this.mapper = mapper;
//        _configuration = configuration;
//        _resizeImageService = resizeImageService;
//    }

//    public async Task<DocumentWithContentDto> ReadDocumentWithContentAsync(Guid documentGuid )
//	{
//		var doc = await uw.Documents.SingleAsync(x => x.Guid == documentGuid, x => x.Content);
//		return mapper.Map<DocumentWithContentDto>(doc);
//	}

//	public async Task<ThumbnailDocumentRes> GetThumbnail(GetThumbnailDocument req)
//	{
//		byte[] thumbnail;
//		var basePath = _configuration["ImagesDirectory:ThumbnailDirectory"];
//        var doc = (await uw.Documents.SingleAsync(x => x.Guid == req.Guid , includeProperties: x=> x.Content));
//        var exactPath = Path.Combine(basePath, $"{doc.Guid}.png");
//		//To Create Directory if its not existed
//		Directory.CreateDirectory(basePath);
//        if (System.IO.File.Exists(exactPath))
//		{
//			return new ThumbnailDocumentRes() { File = System.IO.File.ReadAllBytes(exactPath), ContentType = doc.ContentType };
//		}

//        // if thumbnail does not exit
//        var docAsByteArray = doc.Content.Value;

//        try
//        {
//			var res = await _resizeImageService.ResizeImage(new ResizeByteArrayImageDto()
//			{
//				ContentType = doc.ContentType,
//				File = docAsByteArray,
//				MaxHeight = req.MaxHeight ?? 40,
//				MaxWeidth = req.MaxWeidth ?? 40,
//				Quality = req.Quality ?? 80
//			});

//			thumbnail = res.DocAsBytes;
//			System.IO.File.WriteAllBytes(exactPath, thumbnail);
//			return new ThumbnailDocumentRes() { File = res.DocAsBytes , ContentType = res.ContentType};
//		}
//		catch (Exception)
//		{
//            throw new Exception("doc type is not Resizeable");
//		}


//    }

//}
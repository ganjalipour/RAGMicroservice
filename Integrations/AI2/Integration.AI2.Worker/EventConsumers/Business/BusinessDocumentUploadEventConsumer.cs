using Amazon.S3;
using MassTransit;
using VatanAI.Integration.AI2.Entity.Entities;
using VatanAI.Integration.AI2.Service.Common;
using VatanAI.Shared.Common.VatanAIApplication.Enums;
using VatanAI.Shared.Common.VatanAIApplication.Enums.Core;
namespace VatanAI.Integration.AI2.Worker.EventConsumers.Business;

public class BusinessDocumentUploadEventConsumer : IConsumer<BusinessDocumentUploadEvent>
{
    private readonly DocumentService _documentService;
    private readonly IAmazonS3 s3;

    public BusinessDocumentUploadEventConsumer(DocumentService documentService, IAmazonS3 s3)
    {
        _documentService = documentService;
        this.s3 = s3;
    }
    public async Task Consume(ConsumeContext<BusinessDocumentUploadEvent> context)
    {

        var message = context.Message;
        try
        {
            var source = SourceID.ProductsAndServices;

            switch (message.DocumentType)
            {
                case BusinessDocumentType.BusinessProducts:
                    source = SourceID.BusinessProducts;
                    break;
                case BusinessDocumentType.BusinessServices:
                    source = SourceID.BusinessServices;
                    break;
                case BusinessDocumentType.ProductsAndServices:
                    source = SourceID.ProductsAndServices;
                    break;
                case BusinessDocumentType.General:
                    source = SourceID.General;
                    break;
                case BusinessDocumentType.PersonalResume:
                    source = SourceID.PersonalResume;
                    break;
                default:
                    break;
            }


            var response = await s3.GetObjectAsync(message.BucketName, message.ObjectKey);
            await _documentService.UpdateFileVectorDBwithAIModelAsync(response.ResponseStream, message.FileName, source,
                message.BusinessId,message.ObjectKey);
        }
        catch (SubscriptionExpiredException ex)
        {
        }

    }
}

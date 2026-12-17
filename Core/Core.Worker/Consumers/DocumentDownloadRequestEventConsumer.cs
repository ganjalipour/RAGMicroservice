namespace VatanAI.Core.Worker.Consumers;

using Amazon.S3;
using Amazon.S3.Model;
using Dot0.ObjectStorage.S3;
using MassTransit;
using VatanAI.Shared.Common.VatanAIApplication.Enums;
using VatanAI.Shared.Events.Core;

/// <summary>
/// Downloads a business document and put it in object store
/// </summary>
public class DocumentDownloadRequestEventConsumer(
    CoreDbContext db,
    IHttpClientFactory httpFactory,
    IConfiguration configuration,
    IAmazonS3 s3)
    : IConsumer<DocumentDownloadRequestEvent>
{
    public async Task Consume(ConsumeContext<DocumentDownloadRequestEvent> context)
    {
        long contentLength;
        string mimeType;
        var message = context.Message;

        // Object store
        var os = configuration.GetSection("Global:ObjectStorage");
        var publicBucketName = os["PublicBucketName"];
        var privateBucketName = os["PrivateBucketName"];

        var bucketName = privateBucketName;
        var objectKey = $"biz/{message.BusinessId}/docs/{message.DocumentIdentifier}";

        var objectExist = await s3.ObjectExistsAsync(bucketName, objectKey);
        if (objectExist)
        {
            var metaData = await s3.GetObjectMetadataAsync(bucketName, objectKey);
            contentLength = metaData.ContentLength;
            mimeType = metaData.ContentType;
        }
        else
        {
            // Open a connection to source URL
            using var http = httpFactory.CreateClient();
            using var response = await http.GetAsync(message.DownloadUrl, HttpCompletionOption.ResponseHeadersRead);
            response.EnsureSuccessStatusCode();
            contentLength = response.Content.Headers.ContentLength!.Value;

            // Check quota and update usage
            //var subscription = await db.Subscriptions.SingleAsync(x => x.BusinessId == message.BusinessId);
            //if (!subscription.HasAvailableQuotaFor(contentLength))
            //{
            //    // Publish event and exit
            //    return;
            //}

            // Put
            await using var contentStream = await response.Content.ReadAsStreamAsync();
            var putRequest = new PutObjectRequest
            {
                BucketName = bucketName,
                Key = objectKey,
                InputStream = contentStream,
                ContentType = message.MimeType
            };
            putRequest.Headers.ContentLength = contentLength;
            // putRequest.Metadata.Add("original-filename", message.FileName);

            var putResponse = await s3.PutObjectAsync(putRequest);
        }

        // Save in DB
        var document = await db.Documents
            .SingleOrDefaultAsync(x => x.BusinessId == message.BusinessId && x.ObjectKey == objectKey);

        if (document == null)
        {
            document = new Document(message.BusinessId)
            {
                Type = BusinessDocumentType.General,
                IsPublic = message.IsPublic,
                IsProcessedByAI = message.IsProcessedByAI,
                ObjectKey = objectKey,
                Size = contentLength,
                MimeType = message.MimeType,
                FileName = message.FileName,
            };

            db.Documents.Add(document);
            await db.SaveChangesAsync();
        }

        // Publish event
        var putEvent = new BusinessDocumentUploadEvent()
        {
            BusinessId = message.BusinessId,
            DocumentType = message.DocumentType,
            IsPublic = message.IsPublic,
            IsProcessedByAI = message.IsProcessedByAI,
            BucketName = bucketName,
            ObjectKey = objectKey,
            MimeType = message.MimeType!,
            FileName = message.FileName,
        };

        await context.Publish(putEvent);
    }
}

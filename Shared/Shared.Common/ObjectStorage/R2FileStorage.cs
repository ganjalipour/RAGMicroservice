using Amazon.S3;
using Amazon.S3.Model;
using Microsoft.Extensions.Logging;

namespace VatanAI.Shared.Common.ObjectStorage;

/// <summary>
/// R2/S3-compatible file storage implementation.
/// Uses the shared IAmazonS3 client registered via AddAppObjectStorage.
/// </summary>
public class R2FileStorage : IFileStorage
{
    private readonly IAmazonS3 _s3Client;
    private readonly ILogger<R2FileStorage> _logger;
    private static readonly TimeSpan DefaultSignedUrlExpiry = TimeSpan.FromHours(1);

    public R2FileStorage(IAmazonS3 s3Client, ILogger<R2FileStorage> logger)
    {
        _s3Client = s3Client;
        _logger = logger;
    }

    public async Task<string> SaveAsync(string bucket, string key, Stream content, string? contentType = null, CancellationToken ct = default)
    {
        var request = new PutObjectRequest
        {
            BucketName = bucket,
            Key = key,
            InputStream = content,
            ContentType = contentType ?? "application/octet-stream"
        };

        await _s3Client.PutObjectAsync(request, ct);
        _logger.LogDebug("Saved file to {Bucket}/{Key}", bucket, key);

        return key;
    }

    public async Task<string> SaveAsync(string bucket, string fileName, int businessId, Stream content, string? contentType = null, CancellationToken ct = default)
    {
        var extension = Path.GetExtension(fileName);
        var key = $"{businessId}/{Guid.NewGuid()}{extension}";

        await SaveAsync(bucket, key, content, contentType, ct);
        return key;
    }

    public async Task<Stream> GetAsync(string bucket, string key, CancellationToken ct = default)
    {
        var request = new GetObjectRequest
        {
            BucketName = bucket,
            Key = key
        };

        var response = await _s3Client.GetObjectAsync(request, ct);

        // Copy to MemoryStream to allow the response to be disposed
        var memoryStream = new MemoryStream();
        await response.ResponseStream.CopyToAsync(memoryStream, ct);
        memoryStream.Position = 0;

        return memoryStream;
    }

    public async Task DeleteAsync(string bucket, string key, CancellationToken ct = default)
    {
        var request = new DeleteObjectRequest
        {
            BucketName = bucket,
            Key = key
        };

        await _s3Client.DeleteObjectAsync(request, ct);
        _logger.LogDebug("Deleted file {Bucket}/{Key}", bucket, key);
    }

    public async Task<bool> ExistsAsync(string bucket, string key, CancellationToken ct = default)
    {
        try
        {
            var request = new GetObjectMetadataRequest
            {
                BucketName = bucket,
                Key = key
            };

            await _s3Client.GetObjectMetadataAsync(request, ct);
            return true;
        }
        catch (AmazonS3Exception ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return false;
        }
    }

    public Task<string> GetSignedUrlAsync(string bucket, string key, TimeSpan? expiry = null, CancellationToken ct = default)
    {
        var request = new GetPreSignedUrlRequest
        {
            BucketName = bucket,
            Key = key,
            Expires = DateTime.UtcNow.Add(expiry ?? DefaultSignedUrlExpiry),
            Verb = HttpVerb.GET
        };

        var url = _s3Client.GetPreSignedURL(request);
        return Task.FromResult(url);
    }
}

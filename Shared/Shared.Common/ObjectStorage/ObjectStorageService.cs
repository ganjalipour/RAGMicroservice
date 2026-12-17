using VatanAI.Shared.Common.ObjectStorage.R2;
namespace VatanAI.Shared.Common.ObjectStorage;

/// <summary>
/// App object storage service
/// </summary>
public class ObjectStorageService
{
    R2ObjectStorageBucket _privateBucket;
    R2ObjectStorageBucket _publicBucket;

    public R2ObjectStorageBucket PrivateBucket => _privateBucket;
    public R2ObjectStorageBucket PublicBucket => _publicBucket;

    public ObjectStorageService(string privateBucketName, string publicBucketName, string publicBucketCdnUrl)
    {
        _privateBucket = new R2ObjectStorageBucket(privateBucketName, 1);
        _publicBucket = new R2ObjectStorageBucket(publicBucketName, 2, publicBucketCdnUrl);
    }

    public R2ObjectStorageBucket GetBucket(int code)
    {
        return code switch
        {
            1 => _privateBucket,
            2 => _publicBucket,
            _ => throw new ArgumentException("Invalid bucket code"),
        };
    }

    public string GenerateObjectKey()
    {
        return Guid.NewGuid().ToString("N");
    }
}

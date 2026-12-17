namespace VatanAI.Shared.Common.ObjectStorage.R2;

public class R2ObjectStorageBucket(string name, int code, string? cdnUrl = null)
{
    public string Name => name;
    public int Code => code;
    public string? CdnUrl => cdnUrl;

    /// <summary>
    /// Is this bucket a public bucket
    /// </summary>
    public bool IsPublic => !string.IsNullOrEmpty(cdnUrl);

    /// <summary>
    /// Get CDN download url of an object stored in this bucket.
    /// </summary>
    public virtual string GetCdnDownloadUrl(string objectKey)
    {
        if (!IsPublic)
        {
            throw new InvalidOperationException("This is not a public bucket and has no public download url");
        }

        return $"{CdnUrl}/{objectKey}";
    }
}

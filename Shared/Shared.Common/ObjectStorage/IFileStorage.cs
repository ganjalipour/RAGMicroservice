namespace VatanAI.Shared.Common.ObjectStorage;

/// <summary>
/// Abstraction for file storage operations (S3/R2/local).
/// Use this interface for all file storage needs across microservices.
/// </summary>
public interface IFileStorage
{
    /// <summary>
    /// Saves a file and returns the storage path/key.
    /// </summary>
    Task<string> SaveAsync(string bucket, string key, Stream content, string? contentType = null, CancellationToken ct = default);

    /// <summary>
    /// Saves a file with auto-generated key and returns the storage path.
    /// </summary>
    Task<string> SaveAsync(string bucket, string fileName, int businessId, Stream content, string? contentType = null, CancellationToken ct = default);

    /// <summary>
    /// Gets a file stream by bucket and key.
    /// </summary>
    Task<Stream> GetAsync(string bucket, string key, CancellationToken ct = default);

    /// <summary>
    /// Deletes a file by bucket and key.
    /// </summary>
    Task DeleteAsync(string bucket, string key, CancellationToken ct = default);

    /// <summary>
    /// Checks if a file exists.
    /// </summary>
    Task<bool> ExistsAsync(string bucket, string key, CancellationToken ct = default);

    /// <summary>
    /// Gets a pre-signed URL for downloading the file.
    /// </summary>
    Task<string> GetSignedUrlAsync(string bucket, string key, TimeSpan? expiry = null, CancellationToken ct = default);
}

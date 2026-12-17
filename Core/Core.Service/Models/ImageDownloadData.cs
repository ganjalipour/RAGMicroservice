namespace VatanAI.Core.Service.Models;

/// <summary>
/// Data structure for downloaded image content
/// </summary>
public class ImageDownloadData
{
    /// <summary>
    /// Image content as byte array
    /// </summary>
    public byte[] Content { get; set; } = Array.Empty<byte>();

    /// <summary>
    /// MIME content type (e.g., "image/jpeg")
    /// </summary>
    public string ContentType { get; set; } = string.Empty;

    /// <summary>
    /// Suggested filename for download
    /// </summary>
    public string FileName { get; set; } = string.Empty;
}

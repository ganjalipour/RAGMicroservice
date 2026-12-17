namespace VatanAI.Core.PublicApi.Controllers;

[ApiController]
[AllowAnonymous]
[Route("core/[controller]")]
public class ImageController : ControllerBase
{
    public ImageController()
    {
        //_imageStorage = imageStorage;
    }

    /// <summary>
    /// Upload a single image
    /// </summary>
    /// <param name="file">The image file to upload</param>
    /// <param name="folder">Optional folder to organize the image (e.g., "avatars", "gallery")</param>
    /// <returns>CDN URL of the uploaded image</returns>
    //[HttpPost("upload")]
    //public async Task<IActionResult> UploadImage(IFormFile file, [FromQuery] string? folder = null)
    //{
    //    try
    //    {
    //        if (file == null || file.Length == 0)
    //            return BadRequest("No file provided");

    //        // Optional: Add file size validation
    //        const int maxFileSize = 10 * 1024 * 1024; // 10MB
    //        if (file.Length > maxFileSize)
    //            return BadRequest("File size exceeds 10MB limit");

    //        //var cdnUrl = await _imageStorage.UploadImageAsync(file, folder);

    //        // Apply CDN URL conversion to ensure consistent CDN URLs
    //        //var finalCdnUrl = ConvertToCdnUrl(cdnUrl);

    //        //return Ok(new { url = finalCdnUrl, fileName = file.FileName });
    //    }
    //    catch (ArgumentException ex)
    //    {
    //        return BadRequest(ex.Message);
    //    }
    //    catch (Exception ex)
    //    {
    //        return StatusCode(500, $"Error uploading image: {ex.Message}");
    //    }
    //}

    /// <summary>
    /// Upload multiple images
    /// </summary>
    /// <param name="files">Collection of image files to upload</param>
    /// <param name="folder">Optional folder to organize the images</param>
    /// <returns>List of CDN URLs of the uploaded images</returns>
    //[HttpPost("upload-multiple")]
    //public async Task<IActionResult> UploadImages(IFormFileCollection files, [FromQuery] string? folder = null)
    //{
    //    try
    //    {
    //        if (files == null || files.Count == 0)
    //            return BadRequest("No files provided");

    //        // Optional: Add validation for total files count
    //        if (files.Count > 20)
    //            return BadRequest("Cannot upload more than 20 files at once");

    //        var cdnUrls = await _imageStorage.UploadImagesAsync(files, folder);

    //        var results = files.Select((file, index) => new
    //        {
    //            fileName = file.FileName,
    //            url = index < cdnUrls.Count ? ConvertToCdnUrl(cdnUrls[index]) : null // Apply CDN URL conversion
    //        }).ToList();

    //        return Ok(new { uploadedImages = results });
    //    }
    //    catch (ArgumentException ex)
    //    {
    //        return BadRequest(ex.Message);
    //    }
    //    catch (Exception ex)
    //    {
    //        return StatusCode(500, $"Error uploading images: {ex.Message}");
    //    }
    //}

    /// <summary>
    /// Delete an image by its CDN URL
    /// </summary>
    /// <param name="url">The CDN URL of the image to delete</param>
    //[HttpDelete]
    //public async Task<IActionResult> DeleteImage([FromQuery] string url)
    //{
    //    try
    //    {
    //        if (string.IsNullOrEmpty(url))
    //            return BadRequest("URL is required");

    //        await _imageStorage.DeleteImageAsync(url);

    //        return Ok(new { message = "Image deleted successfully" });
    //    }
    //    catch (Exception ex)
    //    {
    //        return StatusCode(500, $"Error deleting image: {ex.Message}");
    //    }
    //}

    /// <summary>
    /// Delete multiple images by their CDN URLs
    /// </summary>
    /// <param name="urls">List of CDN URLs to delete</param>
    //[HttpDelete("multiple")]
    //public async Task<IActionResult> DeleteImages([FromBody] List<string> urls)
    //{
    //    try
    //    {
    //        if (urls == null || urls.Count == 0)
    //            return BadRequest("URLs are required");

    //        await _imageStorage.DeleteImagesAsync(urls);

    //        return Ok(new { message = $"Deleted {urls.Count} images successfully" });
    //    }
    //    catch (Exception ex)
    //    {
    //        return StatusCode(500, $"Error deleting images: {ex.Message}");
    //    }
    //}

    /// <summary>
    /// Check if an image exists
    /// </summary>
    /// <param name="url">The CDN URL of the image to check</param>
    //[HttpHead]
    //public async Task<IActionResult> CheckImageExists([FromQuery] string url)
    //{
    //    try
    //    {
    //        if (string.IsNullOrEmpty(url))
    //            return BadRequest();

    //        var exists = await _imageStorage.ImageExistsAsync(url);

    //        return exists ? Ok() : NotFound();
    //    }
    //    catch (Exception)
    //    {
    //        return StatusCode(500);
    //    }
    //}

    /// <summary>
    /// Convert R2 URLs to CDN URLs for cost optimization and CORS compliance
    /// </summary>
    /// <param name="imageUrl">The original image URL (may be R2 or CDN)</param>
    /// <returns>CDN URL</returns>
    //private string ConvertToCdnUrl(string? imageUrl)
    //{
    //    if (string.IsNullOrEmpty(imageUrl))
    //        return imageUrl ?? string.Empty;

    //    // Convert direct R2 URLs to CDN URLs
    //    var r2Endpoint = Environment.GetEnvironmentVariable("R2_ENDPOINT")
    //             ?? (HttpContext.RequestServices.GetService(typeof(IConfiguration)) as IConfiguration)?["R2:Endpoint"];
    //    var cdnEndpoint = Environment.GetEnvironmentVariable("CDN_ENDPOINT")
    //              ?? (HttpContext.RequestServices.GetService(typeof(IConfiguration)) as IConfiguration)?["CDN:Endpoint"];
    //    if (string.IsNullOrEmpty(r2Endpoint) || string.IsNullOrEmpty(cdnEndpoint))
    //        return imageUrl;

    //    if (imageUrl.StartsWith(r2Endpoint))
    //    {
    //        return imageUrl.Replace(r2Endpoint, cdnEndpoint);
    //    }

    //    return imageUrl;
    //}
}

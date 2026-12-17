//using VatanAI.Shared.Common.Enums.Core;
//using VatanAI.Shared.Common.Security.Authorization;
//namespace VatanAI.Core.PublicApi.Controllers;

//[ApiController]
////[Authorize(Policy = AuthorizationPolicies.Business)]
//[Route("core/[controller]")]
//public class GalleryController(ObjectMetadataService galleryService)
//    : ControllerBase
//{
//    //private readonly ImageStorageService _imageStorage = imageStorage;

//    /// <summary>
//    /// Upload a single image to shop gallery
//    /// </summary>
//    /// <param name="shopId">Shop ID</param>
//    /// <param name="file">Image file</param>
//    /// <param name="type">Gallery item type (default: Image)</param>
//    /// <param name="description">Optional description</param>
//    [HttpPost("shop/{shopId:int}/upload")]
//    public async Task<IActionResult> UploadGalleryImage(
//        int shopId,
//        IFormFile file,
//        [FromQuery] ObjectContentType type = ObjectContentType.Image,
//        [FromQuery] string? description = null)
//    {
//        try
//        {
//            if (file == null || file.Length == 0)
//            {
//                return BadRequest("No file provided");
//            }

//            // Optional: Add authorization check here
//            // if (!await CanUserAccessShop(shopId)) return Forbid();

//            var galleryItem = await galleryService.CreateGalleryItemAsync(shopId, file, type, description);

//            return Ok(new
//            {
//                id = galleryItem.Id,
//                imageUrl = ConvertToCdnUrl(galleryItem.Key), // Convert R2 URLs to CDN URLs
//                type = galleryItem.ContentType.ToString(),
//                description = galleryItem.Description,
//                createDate = galleryItem.CreateDate
//            });
//        }
//        catch (ArgumentException ex)
//        {
//            return BadRequest(ex.Message);
//        }
//        catch (Exception ex)
//        {
//            return StatusCode(500, $"Error uploading gallery image: {ex.Message}");
//        }
//    }

//    /// <summary>
//    /// Upload multiple images to shop gallery
//    /// </summary>
//    /// <param name="shopId">Shop ID</param>
//    /// <param name="files">Image files</param>
//    /// <param name="type">Gallery item type (default: Image)</param>
//    [HttpPost("shop/{shopId:int}/upload-multiple")]
//    public async Task<IActionResult> UploadMultipleGalleryImages(
//        int shopId,
//        IFormFileCollection files,
//        [FromQuery] ObjectContentType type = ObjectContentType.Image)
//    {
//        try
//        {
//            if (files == null || files.Count == 0)
//                return BadRequest("No files provided");

//            if (files.Count > 20)
//                return BadRequest("Cannot upload more than 20 files at once");

//            // Optional: Add authorization check here
//            // if (!await CanUserAccessShop(shopId)) return Forbid();

//            var galleryItems = await galleryService.CreateGalleryItemsAsync(shopId, files, type);

//            var results = galleryItems.Select(item => new
//            {
//                id = item.Id,
//                imageUrl = ConvertToCdnUrl(item.Key), // Convert R2 URLs to CDN URLs
//                type = item.ContentType.ToString(),
//                description = item.Description,
//                createDate = item.CreateDate
//            }).ToList();

//            return Ok(new { uploadedItems = results });
//        }
//        catch (ArgumentException ex)
//        {
//            return BadRequest(ex.Message);
//        }
//        catch (Exception ex)
//        {
//            return StatusCode(500, $"Error uploading gallery images: {ex.Message}");
//        }
//    }

//    /// <summary>
//    /// Get all gallery items for a shop
//    /// </summary>
//    /// <param name="shopId">Shop ID</param>
//    /// <param name="type">Optional filter by type</param>
//    [HttpGet("shop/{shopId:int}")]
//    public async Task<IActionResult> GetShopGallery(int shopId, [FromQuery] ObjectContentType? type = null)
//    {
//        try
//        {
//            var galleryItems = await galleryService.GetShopGalleryItemsAsync(shopId, type);

//            var results = galleryItems.Select(item => new
//            {
//                id = item.Id,
//                imageUrl = ConvertToCdnUrl(item.Key), // Convert R2 URLs to CDN URLs
//                type = item.ContentType.ToString(),
//                description = item.Description,
//                createDate = item.CreateDate
//            }).ToList();

//            return Ok(results);
//        }
//        catch (Exception ex)
//        {
//            return StatusCode(500, $"Error retrieving gallery: {ex.Message}");
//        }
//    }

//    /// <summary>
//    /// Update gallery item image
//    /// </summary>
//    /// <param name="galleryItemId">Gallery item ID</param>
//    /// <param name="file">New image file</param>
//    [HttpPut("{galleryItemId:int}/image")]
//    public async Task<IActionResult> UpdateGalleryItemImage(int galleryItemId, IFormFile file)
//    {
//        try
//        {
//            if (file == null || file.Length == 0)
//                return BadRequest("No file provided");

//            // Optional: Add authorization check here
//            // if (!await CanUserAccessGalleryItem(galleryItemId)) return Forbid();

//            var galleryItem = await galleryService.UpdateGalleryItemImageAsync(galleryItemId, file);

//            return Ok(new
//            {
//                id = galleryItem.Id,
//                imageUrl = ConvertToCdnUrl(galleryItem.Key), // Convert R2 URLs to CDN URLs
//                message = "Image updated successfully"
//            });
//        }
//        catch (ArgumentException ex)
//        {
//            return BadRequest(ex.Message);
//        }
//        catch (Exception ex)
//        {
//            return StatusCode(500, $"Error updating gallery image: {ex.Message}");
//        }
//    }

//    /// <summary>
//    /// Delete a gallery item and its image
//    /// </summary>
//    /// <param name="galleryItemId">Gallery item ID</param>
//    [HttpDelete("{galleryItemId:int}")]
//    public async Task<IActionResult> DeleteGalleryItem(int galleryItemId)
//    {
//        try
//        {
//            // Optional: Add authorization check here
//            // if (!await CanUserAccessGalleryItem(galleryItemId)) return Forbid();

//            await galleryService.DeleteGalleryItemAsync(galleryItemId);

//            return Ok(new { message = "Gallery item deleted successfully" });
//        }
//        catch (Exception ex)
//        {
//            return StatusCode(500, $"Error deleting gallery item: {ex.Message}");
//        }
//    }

//    /// <summary>
//    /// Delete multiple gallery items and their images
//    /// </summary>
//    /// <param name="galleryItemIds">List of gallery item IDs</param>
//    [HttpDelete("multiple")]
//    public async Task<IActionResult> DeleteMultipleGalleryItems([FromBody] List<int> galleryItemIds)
//    {
//        try
//        {
//            if (galleryItemIds == null || galleryItemIds.Count == 0)
//                return BadRequest("No gallery item IDs provided");

//            // Optional: Add authorization check here
//            // if (!await CanUserAccessGalleryItems(galleryItemIds)) return Forbid();

//            await galleryService.DeleteGalleryItemsAsync(galleryItemIds);

//            return Ok(new { message = $"Deleted {galleryItemIds.Count} gallery items successfully" });
//        }
//        catch (Exception ex)
//        {
//            return StatusCode(500, $"Error deleting gallery items: {ex.Message}");
//        }
//    }

//    /// <summary>
//    /// Check for gallery items with missing images (for maintenance)
//    /// </summary>
//    /// <param name="shopId">Shop ID</param>
//    [HttpGet("shop/{shopId:int}/missing-images")]
//    public async Task<IActionResult> GetGalleryItemsWithMissingImages(int shopId)
//    {
//        try
//        {
//            // Optional: Add authorization check here (admin only)
//            // if (!await IsAdmin()) return Forbid();

//            var itemsWithMissingImages = await galleryService.GetGalleryItemsWithMissingImagesAsync(shopId);

//            var results = itemsWithMissingImages.Select(item => new
//            {
//                id = item.Id,
//                missingImageUrl = ConvertToCdnUrl(item.Key), // Convert R2 URLs to CDN URLs
//                type = item.ContentType.ToString(),
//                description = item.Description,
//                createDate = item.CreateDate
//            }).ToList();

//            return Ok(new
//            {
//                missingImagesCount = results.Count,
//                items = results
//            });
//        }
//        catch (Exception ex)
//        {
//            return StatusCode(500, $"Error checking for missing images: {ex.Message}");
//        }
//    }

//    /// <summary>
//    /// Download image by gallery item ID (proxy endpoint for R2 images)
//    /// </summary>
//    /// <param name="galleryItemId">Gallery item ID</param>
//    [HttpGet("{galleryItemId:int}/download")]
//    public async Task<IActionResult> DownloadGalleryImage(int galleryItemId)
//    {
//        try
//        {
//            var imageData = await galleryService.DownloadGalleryImageAsync(galleryItemId);

//            if (imageData == null)
//                return NotFound("Gallery item not found or image not available");

//            return File(imageData.Content, imageData.ContentType, imageData.FileName);
//        }
//        catch (Exception ex)
//        {
//            return StatusCode(500, $"Error downloading image: {ex.Message}");
//        }
//    }

//    /// <summary>
//    /// Convert storage key to CDN URL
//    /// </summary>
//    /// <param name="storageKey">Storage key/Object ID</param>
//    /// <returns>CDN URL</returns>
//    private string ConvertToCdnUrl(string storageKey)
//    {
//        if (string.IsNullOrEmpty(storageKey))
//            return storageKey ?? string.Empty;

//        // Convert direct R2 URLs to CDN URLs
//        var r2Endpoint = Environment.GetEnvironmentVariable("R2_ENDPOINT")
//                 ?? (HttpContext.RequestServices.GetService(typeof(IConfiguration)) as IConfiguration)?["R2:Endpoint"];
//        var cdnEndpoint = Environment.GetEnvironmentVariable("CDN_ENDPOINT")
//                  ?? (HttpContext.RequestServices.GetService(typeof(IConfiguration)) as IConfiguration)?["CDN:Endpoint"];
//        if (string.IsNullOrEmpty(r2Endpoint) || string.IsNullOrEmpty(cdnEndpoint))
//            return storageKey;

//        if (storageKey.StartsWith(r2Endpoint))
//        {
//            return storageKey.Replace(r2Endpoint, cdnEndpoint);
//        }

//        return storageKey;
//    }
//}

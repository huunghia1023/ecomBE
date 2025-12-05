using ecomBE.Application.DTOs;
using ecomBE.Application.Interfaces;
using ecomBE.Core.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ecomBE.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ProductImageController : ControllerBase
    {
        private readonly IProductImageService _productImageService;
        private readonly IFileStorageService _fileStorageService;
        private readonly ILogger<ProductImageController> _logger;

        public ProductImageController(
            IProductImageService productImageService,
            IFileStorageService fileStorageService,
            ILogger<ProductImageController> logger)
        {
            _productImageService = productImageService;
            _fileStorageService = fileStorageService;
            _logger = logger;
        }

        /// <summary>
        /// Upload a new product image
        /// </summary>
        /// <param name="request">Upload request containing file and metadata</param>
        /// <returns>The uploaded image details</returns>
        [HttpPost("upload")]
        [Consumes("multipart/form-data")]
        [ProducesResponseType(typeof(ProductImageDTO), StatusCodes.Status201Created)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProductImageDTO>> UploadImage([FromForm] ProductImageUploadRequest request)
        {
            string? fileName = null;
            
            try
            {
                if (request.Image == null || request.Image.Length == 0)
                {
                    return BadRequest("Image file is required");
                }

                if (request.ProductId == Guid.Empty)
                {
                    return BadRequest("Product ID is required");
                }

                // Step 1: Save file using FileStorageService
                fileName = await _fileStorageService.SaveFileAsync(request.Image, "products");
                
                _logger.LogInformation("File saved successfully: {FileName} for product {ProductId}", fileName, request.ProductId);

                // Step 2: Create DTO with file information for business logic
                var uploadDto = new ProductImageUploadDTO
                {
                    ProductId = request.ProductId,
                    FileUrl = fileName,
                    MimeType = request.Image.ContentType,
                    SortOrder = request.SortOrder,
                    Description = request.Description
                };

                // Step 3: Call service to handle business logic and database operations
                var result = await _productImageService.UploadImageAsync(uploadDto);
                
                _logger.LogInformation("Image uploaded successfully for product {ProductId}", request.ProductId);
                
                return CreatedAtAction(nameof(GetImageById), new { id = result.Id }, result);
            }
            catch (ArgumentException ex)
            {
                // If we saved a file but business logic failed, clean it up
                if (!string.IsNullOrEmpty(fileName))
                {
                    try
                    {
                        await _fileStorageService.DeleteFileAsync(fileName);
                        _logger.LogInformation("Cleaned up file {FileName} after business logic failure", fileName);
                    }
                    catch (Exception deleteEx)
                    {
                        _logger.LogWarning(deleteEx, "Failed to clean up file {FileName} after business logic failure", fileName);
                    }
                }
                
                _logger.LogWarning("Invalid upload request for product {ProductId}: {Error}", request.ProductId, ex.Message);
                return BadRequest(ex.Message);
            }
            catch (Exception ex)
            {
                // If we saved a file but something else failed, clean it up
                if (!string.IsNullOrEmpty(fileName))
                {
                    try
                    {
                        await _fileStorageService.DeleteFileAsync(fileName);
                        _logger.LogInformation("Cleaned up file {FileName} after unexpected error", fileName);
                    }
                    catch (Exception deleteEx)
                    {
                        _logger.LogWarning(deleteEx, "Failed to clean up file {FileName} after unexpected error", fileName);
                    }
                }
                
                _logger.LogError(ex, "Error uploading image for product {ProductId}", request.ProductId);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while uploading the image");
            }
        }

        /// <summary>
        /// Get all images for a specific product
        /// </summary>
        /// <param name="productId">The product ID</param>
        /// <returns>List of product images</returns>
        [HttpGet("product/{productId}")]
        [ProducesResponseType(typeof(IEnumerable<ProductImageDTO>), StatusCodes.Status200OK)]
        public async Task<ActionResult<IEnumerable<ProductImageDTO>>> GetProductImages(Guid productId)
        {
            try
            {
                var images = await _productImageService.GetProductImagesAsync(productId);
                return Ok(images);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving images for product {ProductId}", productId);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while retrieving the images");
            }
        }

        /// <summary>
        /// Get a specific image by ID
        /// </summary>
        /// <param name="id">The image ID</param>
        /// <returns>The image details</returns>
        [HttpGet("{id}")]
        [ProducesResponseType(typeof(ProductImageDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProductImageDTO>> GetImageById(Guid id)
        {
            try
            {
                var image = await _productImageService.GetImageByIdAsync(id);
                if (image == null)
                {
                    return NotFound($"Image with ID {id} not found");
                }

                return Ok(image);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving image {ImageId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while retrieving the image");
            }
        }

        /// <summary>
        /// Delete a product image
        /// </summary>
        /// <param name="id">The image ID</param>
        /// <returns>Success status</returns>
        [HttpDelete("{id}")]
        [ProducesResponseType(StatusCodes.Status204NoContent)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> DeleteImage(Guid id)
        {
            try
            {
                var deleted = await _productImageService.DeleteImageAsync(id);
                if (!deleted)
                {
                    return NotFound($"Image with ID {id} not found");
                }

                _logger.LogInformation("Image deleted successfully: {ImageId}", id);
                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting image {ImageId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while deleting the image");
            }
        }

        /// <summary>
        /// Update the sort order of an image
        /// </summary>
        /// <param name="id">The image ID</param>
        /// <param name="sortOrder">The new sort order</param>
        /// <returns>The updated image details</returns>
        [HttpPatch("{id}/sort-order")]
        [ProducesResponseType(typeof(ProductImageDTO), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult<ProductImageDTO>> UpdateImageSortOrder(Guid id, [FromBody] int sortOrder)
        {
            try
            {
                if (sortOrder < 0)
                {
                    return BadRequest("Sort order must be non-negative");
                }

                var updatedImage = await _productImageService.UpdateImageSortOrderAsync(id, sortOrder);
                
                _logger.LogInformation("Image sort order updated: {ImageId} -> {SortOrder}", id, sortOrder);
                
                return Ok(updatedImage);
            }
            catch (ArgumentException ex)
            {
                _logger.LogWarning("Invalid sort order update for image {ImageId}: {Error}", id, ex.Message);
                return NotFound(ex.Message);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating sort order for image {ImageId}", id);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while updating the image");
            }
        }

        /// <summary>
        /// Serve image file directly
        /// </summary>
        /// <param name="fileName">The image file name</param>
        /// <returns>The image file</returns>
        [HttpGet("file/{fileName}")]
        [ProducesResponseType(StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        public async Task<ActionResult> GetImageFile(string fileName)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(fileName))
                {
                    return BadRequest("File name is required");
                }

                var fileExists = await _fileStorageService.FileExistsAsync($"products/{fileName}");
                if (!fileExists)
                {
                    return NotFound($"File {fileName} not found");
                }

                var (content, contentType) = await _fileStorageService.GetFileAsync($"products/{fileName}");
                
                return File(content, contentType, fileName);
            }
            catch (FileNotFoundException)
            {
                return NotFound($"File {fileName} not found");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error serving file {FileName}", fileName);
                return StatusCode(StatusCodes.Status500InternalServerError, "An error occurred while serving the file");
            }
        }
    }
}
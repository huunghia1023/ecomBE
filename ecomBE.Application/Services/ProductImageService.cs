using AutoMapper;
using ecomBE.Application.DTOs;
using ecomBE.Application.Interfaces;
using ecomBE.Core.Interfaces;
using ecomBE.Core.Entities;
using Microsoft.Extensions.Logging;

namespace ecomBE.Application.Services
{
    public class ProductImageService : IProductImageService
    {
        private readonly IProductImageRepository _productImageRepository;
        private readonly IProductRepository _productRepository;
        private readonly IFileStorageService _fileStorageService;
        private readonly IMapper _mapper;
        private readonly ILogger<ProductImageService> _logger;

        public ProductImageService(
            IProductImageRepository productImageRepository,
            IProductRepository productRepository,
            IFileStorageService fileStorageService,
            IMapper mapper,
            ILogger<ProductImageService> logger)
        {
            _productImageRepository = productImageRepository;
            _productRepository = productRepository;
            _fileStorageService = fileStorageService;
            _mapper = mapper;
            _logger = logger;
        }

        public async Task<ProductImageDTO> UploadImageAsync(ProductImageUploadDTO uploadDto)
        {
            try
            {
                // Verify product exists
                var productExists = await _productRepository.ExistsAsync(uploadDto.ProductId);
                if (!productExists)
                {
                    throw new ArgumentException("Product not found", nameof(uploadDto.ProductId));
                }

                // Get the next sort order if not provided
                if (uploadDto.SortOrder == 0)
                {
                    var maxSortOrder = await _productImageRepository.GetMaxSortOrderForProductAsync(uploadDto.ProductId);
                    uploadDto.SortOrder = maxSortOrder + 1;
                }

                // Create product image entity
                var productImage = new ProductImage
                {
                    Id = Guid.NewGuid(),
                    ProductId = uploadDto.ProductId,
                    Url = uploadDto.FileUrl,
                    MimeType = uploadDto.MimeType,
                    SortOrder = uploadDto.SortOrder,
                    CreatedAt = DateTimeOffset.UtcNow
                };

                // Save to database
                var createdImage = await _productImageRepository.CreateAsync(productImage);

                _logger.LogInformation("Image record created successfully for product {ProductId}: {FileUrl}", 
                    uploadDto.ProductId, uploadDto.FileUrl);

                // Get full image with product details for mapping
                var fullImage = await _productImageRepository.GetByIdAsync(createdImage.Id);
                return _mapper.Map<ProductImageDTO>(fullImage);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating image record for product {ProductId}", uploadDto.ProductId);
                throw;
            }
        }

        public async Task<IEnumerable<ProductImageDTO>> GetProductImagesAsync(Guid productId)
        {
            try
            {
                var images = await _productImageRepository.GetByProductIdAsync(productId);
                var imageDtos = _mapper.Map<IEnumerable<ProductImageDTO>>(images);

                // Update URLs to include full path
                foreach (var imageDto in imageDtos)
                {
                    imageDto.Url = _fileStorageService.GetFileUrl(imageDto.Url);
                }

                return imageDtos;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving images for product {ProductId}", productId);
                throw;
            }
        }

        public async Task<ProductImageDTO?> GetImageByIdAsync(Guid imageId)
        {
            try
            {
                var image = await _productImageRepository.GetByIdAsync(imageId);
                if (image == null)
                    return null;

                var imageDto = _mapper.Map<ProductImageDTO>(image);
                imageDto.Url = _fileStorageService.GetFileUrl(imageDto.Url);
                
                return imageDto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving image {ImageId}", imageId);
                throw;
            }
        }

        public async Task<bool> DeleteImageAsync(Guid imageId)
        {
            try
            {
                var image = await _productImageRepository.GetByIdAsync(imageId);
                if (image == null)
                    return false;

                // Delete from storage
                await _fileStorageService.DeleteFileAsync(image.Url);

                // Delete from database
                var deleted = await _productImageRepository.DeleteAsync(imageId);
                
                if (deleted)
                {
                    _logger.LogInformation("Image deleted successfully: {ImageId}", imageId);
                }

                return deleted;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting image {ImageId}", imageId);
                throw;
            }
        }

        public async Task<ProductImageDTO> UpdateImageSortOrderAsync(Guid imageId, int newSortOrder)
        {
            try
            {
                var image = await _productImageRepository.GetByIdAsync(imageId);
                if (image == null)
                    throw new ArgumentException("Image not found", nameof(imageId));

                image.SortOrder = newSortOrder;
                var updatedImage = await _productImageRepository.UpdateAsync(image);

                _logger.LogInformation("Image sort order updated: {ImageId} -> {SortOrder}", imageId, newSortOrder);

                var imageDto = _mapper.Map<ProductImageDTO>(updatedImage);
                imageDto.Url = _fileStorageService.GetFileUrl(imageDto.Url);
                
                return imageDto;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating sort order for image {ImageId}", imageId);
                throw;
            }
        }
    }
}
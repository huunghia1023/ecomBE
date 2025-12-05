using ecomBE.Application.DTOs;

namespace ecomBE.Application.Interfaces
{
    public interface IProductImageService
    {
        Task<ProductImageDTO> UploadImageAsync(ProductImageUploadDTO uploadDto);
        Task<IEnumerable<ProductImageDTO>> GetProductImagesAsync(Guid productId);
        Task<ProductImageDTO?> GetImageByIdAsync(Guid imageId);
        Task<bool> DeleteImageAsync(Guid imageId);
        Task<ProductImageDTO> UpdateImageSortOrderAsync(Guid imageId, int newSortOrder);
    }
}
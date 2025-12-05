using ecomBE.Core.Entities;

namespace ecomBE.Core.Interfaces
{
    public interface IProductImageRepository
    {
        Task<ProductImage> CreateAsync(ProductImage productImage);
        Task<ProductImage?> GetByIdAsync(Guid id);
        Task<IEnumerable<ProductImage>> GetByProductIdAsync(Guid productId);
        Task<ProductImage> UpdateAsync(ProductImage productImage);
        Task<bool> DeleteAsync(Guid id);
        Task<bool> ExistsAsync(Guid id);
        Task<int> GetMaxSortOrderForProductAsync(Guid productId);
    }
}
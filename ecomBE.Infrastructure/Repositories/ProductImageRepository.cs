using ecomBE.Core.Entities;
using ecomBE.Core.Interfaces;
using ecomBE.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace ecomBE.Infrastructure.Repositories
{
    public class ProductImageRepository : IProductImageRepository
    {
        private readonly AppDbContext _context;

        public ProductImageRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<ProductImage> CreateAsync(ProductImage productImage)
        {
            _context.ProductImages.Add(productImage);
            await _context.SaveChangesAsync();
            return productImage;
        }

        public async Task<ProductImage?> GetByIdAsync(Guid id)
        {
            return await _context.ProductImages
                .Include(pi => pi.Product)
                .FirstOrDefaultAsync(pi => pi.Id == id);
        }

        public async Task<IEnumerable<ProductImage>> GetByProductIdAsync(Guid productId)
        {
            return await _context.ProductImages
                .Where(pi => pi.ProductId == productId)
                .OrderBy(pi => pi.SortOrder)
                .Include(pi => pi.Product)
                .ToListAsync();
        }

        public async Task<ProductImage> UpdateAsync(ProductImage productImage)
        {
            _context.ProductImages.Update(productImage);
            await _context.SaveChangesAsync();
            return productImage;
        }

        public async Task<bool> DeleteAsync(Guid id)
        {
            var productImage = await _context.ProductImages.FindAsync(id);
            if (productImage == null)
                return false;

            _context.ProductImages.Remove(productImage);
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> ExistsAsync(Guid id)
        {
            return await _context.ProductImages.AnyAsync(pi => pi.Id == id);
        }

        public async Task<int> GetMaxSortOrderForProductAsync(Guid productId)
        {
            var maxSortOrder = await _context.ProductImages
                .Where(pi => pi.ProductId == productId)
                .MaxAsync(pi => (int?)pi.SortOrder);
            
            return maxSortOrder ?? 0;
        }
    }
}
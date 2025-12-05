using ecomBE.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ecomBE.Core.Interfaces
{
    public interface IProductRepository
    {
        /// <summary>
        /// Retrieves products from database with comprehensive filtering and pagination
        /// Applies keyword search, custom filters, sorting, and pagination to query
        /// Returns tuple containing filtered product list and total count for pagination
        /// </summary>
        Task<(List<Product> Data, int TotalCount)> GetProducts(string? keyword, string? sortBy, bool isDescending, int pageNumber, int pageSize, List<(string FilterType, string FilterValue)> filters);

        /// <summary>
        /// Persists a new product entity with all related variants and images
        /// Sets up proper entity relationships, IDs, and timestamps
        /// Returns the saved product with all navigation properties loaded
        /// </summary>
        Task<Product> AddProduct(Product product);

        /// <summary>
        /// Validates that a product slug is unique across the product catalog
        /// Optionally excludes a specific product ID for update scenarios
        /// Returns true if slug is available for use, false if already taken
        /// </summary>
        Task<bool> IsSlugUniqueAsync(string slug, Guid? excludeProductId = null);

        /// <summary>
        /// Checks if a product exists by ID
        /// Returns true if product exists, false otherwise
        /// </summary>
        Task<bool> ExistsAsync(Guid productId);

        /// <summary>
        /// Gets a product by ID
        /// Returns the product if found, null otherwise
        /// </summary>
        Task<Product?> GetByIdAsync(Guid id);

        /// <summary>
        /// Retrieves products by category ID with comprehensive filtering and pagination
        /// Applies keyword search, sorting, and pagination to category-specific query
        /// Returns tuple containing filtered product list and total count for pagination
        /// </summary>
        Task<(List<Product> Data, int TotalCount)> GetProductsByCategory(Guid categoryId, string? keyword, string? sortBy, bool isDescending, int pageNumber, int pageSize);
    }
}

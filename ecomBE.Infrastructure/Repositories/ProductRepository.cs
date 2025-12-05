using ecomBE.Core.Constants;
using ecomBE.Core.Entities;
using ecomBE.Core.Interfaces;
using ecomBE.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ecomBE.Infrastructure.Repositories
{
    public class ProductRepository: IProductRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger<ProductRepository> _logger;

        public ProductRepository(AppDbContext context, ILogger<ProductRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Retrieves products with comprehensive filtering, searching, and pagination capabilities
        /// Applies keyword search on name and description, custom filters, and sorting options
        /// Returns both the filtered data and total count for pagination purposes
        /// </summary>
        public async Task<(List<Product> Data, int TotalCount)> GetProducts(string? keyword, string? sortBy, bool isDescending, int pageNumber, int pageSize, List<(string FilterType, string FilterValue)> filters)
        {
            _logger.LogDebug("Repository: GetProducts with keyword: {Keyword}, page: {Page}, size: {Size}", 
                keyword, pageNumber, pageSize);

            try
            {
                var query = _context.Products
                    .Include(p => p.Category)
                    .Include(p => p.Variants)
                    .Include(p => p.Images)
                    .AsQueryable();

                //searching
                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    query = query.Where(p => p.Name.Contains(keyword) || p.Description.Contains(keyword));
                    _logger.LogDebug("Applied keyword filter: {Keyword}", keyword);
                }

                //Filtering
                if (filters != null && filters.Count > 0)
                {
                    _logger.LogDebug("Applying {FilterCount} filters", filters.Count);
                    foreach (var (filterType, filterValue) in filters)
                    {
                        if (string.IsNullOrWhiteSpace(filterValue)) continue;
                        switch (filterType)
                        {
                            case FilterTypeConst.name:
                                query = query.Where(p => p.Name.Contains(filterValue));
                                break;
                            case FilterTypeConst.basePrice:
                                query = query.Where(p => p.BasePrice.ToString() == filterValue);
                                break;
                            default:
                                break;
                        }
                    }
                }

                //Sorting
                if(!string.IsNullOrWhiteSpace(sortBy))
                {
                    switch (sortBy)
                    {
                        case FilterTypeConst.name:
                            query = isDescending? query.OrderByDescending(p => p.Name): query.OrderBy(p => p.Name);
                            break;
                        case FilterTypeConst.basePrice:
                            query = isDescending? query.OrderByDescending(p => p.BasePrice): query.OrderBy(p => p.BasePrice);
                            break;
                        default:
                            break;
                    }
                }

                int totalCount = await query.CountAsync();

                //Paging
                List<Product> data = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

                _logger.LogInformation("Repository: Retrieved {DataCount} products, total: {TotalCount}", 
                    data.Count, totalCount);

                return (data, totalCount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Repository: Error in GetProducts");
                throw;
            }
        }

        /// <summary>
        /// Creates a new product with all related entities (variants and images)
        /// Sets up proper IDs, timestamps, and relationships for the product hierarchy
        /// Returns the persisted product with all includes for complete entity mapping
        /// </summary>
        public async Task<Product> AddProduct(Product product)
        {
            _logger.LogInformation("Repository: Adding product {ProductName} with {VariantCount} variants", 
                product.Name, product.Variants.Count);

            try
            {
                product.Id = Guid.NewGuid();
                product.CreatedAt = DateTimeOffset.UtcNow;
                product.UpdatedAt = DateTimeOffset.UtcNow;
                product.IsDeleted = false;

                // Set IDs for variants and images
                foreach (var variant in product.Variants)
                {
                    variant.Id = Guid.NewGuid();
                    variant.ProductId = product.Id;
                    variant.CreatedAt = DateTimeOffset.UtcNow;
                    variant.UpdatedAt = DateTimeOffset.UtcNow;
                }

                foreach (var image in product.Images)
                {
                    image.Id = Guid.NewGuid();
                    image.ProductId = product.Id;
                    image.CreatedAt = DateTimeOffset.UtcNow;
                }

                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Repository: Product saved successfully: {ProductId}", product.Id);

                // Return the product with includes for proper mapping
                return await _context.Products
                    .Include(p => p.Category)
                    .Include(p => p.Variants)
                    .Include(p => p.Images)
                    .FirstOrDefaultAsync(p => p.Id == product.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Repository: Error adding product {ProductName}", product.Name);
                throw;
            }
        }

        /// <summary>
        /// Validates that a product slug is unique across the entire product catalog
        /// Optionally excludes a specific product ID for update scenarios
        /// Returns true if slug is available, false if already in use
        /// </summary>
        public async Task<bool> IsSlugUniqueAsync(string slug, Guid? excludeProductId = null)
        {
            _logger.LogDebug("Repository: Checking slug uniqueness: {Slug}", slug);

            try
            {
                var query = _context.Products.Where(p => p.Slug == slug && !p.IsDeleted);
                
                if (excludeProductId.HasValue)
                {
                    query = query.Where(p => p.Id != excludeProductId.Value);
                }

                var isUnique = !await query.AnyAsync();
                _logger.LogDebug("Repository: Slug {Slug} is unique: {IsUnique}", slug, isUnique);
                return isUnique;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Repository: Error checking slug uniqueness: {Slug}", slug);
                throw;
            }
        }

        /// <summary>
        /// Checks if a product exists by ID
        /// Returns true if product exists, false otherwise
        /// </summary>
        public async Task<bool> ExistsAsync(Guid productId)
        {
            _logger.LogDebug("Repository: Checking product existence: {ProductId}", productId);

            try
            {
                var exists = await _context.Products.AnyAsync(p => p.Id == productId && !p.IsDeleted);
                _logger.LogDebug("Repository: Product {ProductId} exists: {Exists}", productId, exists);
                return exists;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Repository: Error checking product existence: {ProductId}", productId);
                throw;
            }
        }

        /// <summary>
        /// Gets a product by ID
        /// Returns the product if found, null otherwise
        /// </summary>
        public async Task<Product?> GetByIdAsync(Guid id)
        {
            _logger.LogDebug("Repository: Getting product by ID: {ProductId}", id);

            try
            {
                var product = await _context.Products
                    .Include(p => p.Category)
                    .Include(p => p.Variants)
                    .Include(p => p.Images)
                    .FirstOrDefaultAsync(p => p.Id == id && !p.IsDeleted);

                _logger.LogDebug("Repository: Product {ProductId} found: {Found}", id, product != null);
                return product;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Repository: Error getting product by ID: {ProductId}", id);
                throw;
            }
        }

        /// <summary>
        /// Retrieves products by category ID with comprehensive filtering and pagination
        /// Applies keyword search, sorting, and pagination to category-specific query
        /// Returns tuple containing filtered product list and total count for pagination
        /// </summary>
        public async Task<(List<Product> Data, int TotalCount)> GetProductsByCategory(Guid categoryId, string? keyword, string? sortBy, bool isDescending, int pageNumber, int pageSize)
        {
            _logger.LogDebug("Repository: GetProductsByCategory for category: {CategoryId}, keyword: {Keyword}, page: {Page}, size: {Size}", 
                categoryId, keyword, pageNumber, pageSize);

            try
            {
                var query = _context.Products
                    .Include(p => p.Category)
                    .Include(p => p.Variants)
                    .Include(p => p.Images)
                    .Where(p => p.CategoryId == categoryId && !p.IsDeleted)
                    .AsQueryable();

                // Apply keyword search
                if (!string.IsNullOrWhiteSpace(keyword))
                {
                    query = query.Where(p => p.Name.Contains(keyword) || 
                                           (p.Description != null && p.Description.Contains(keyword)));
                    _logger.LogDebug("Repository: Applied keyword filter: {Keyword}", keyword);
                }

                // Apply sorting
                if (!string.IsNullOrWhiteSpace(sortBy))
                {
                    switch (sortBy.ToLower())
                    {
                        case "name":
                            query = isDescending ? query.OrderByDescending(p => p.Name) : query.OrderBy(p => p.Name);
                            break;
                        case "baseprice":
                        case "price":
                            query = isDescending ? query.OrderByDescending(p => p.BasePrice) : query.OrderBy(p => p.BasePrice);
                            break;
                        case "createdat":
                        case "created":
                            query = isDescending ? query.OrderByDescending(p => p.CreatedAt) : query.OrderBy(p => p.CreatedAt);
                            break;
                        default:
                            // Default sorting by creation date (newest first)
                            query = query.OrderByDescending(p => p.CreatedAt);
                            break;
                    }
                    _logger.LogDebug("Repository: Applied sorting: {SortBy}, descending: {IsDescending}", sortBy, isDescending);
                }
                else
                {
                    // Default sorting by creation date (newest first)
                    query = query.OrderByDescending(p => p.CreatedAt);
                }

                // Get total count before pagination
                int totalCount = await query.CountAsync();

                // Apply pagination
                List<Product> data = await query
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync();

                _logger.LogInformation("Repository: Retrieved {DataCount} products for category {CategoryId}, total: {TotalCount}", 
                    data.Count, categoryId, totalCount);

                return (data, totalCount);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Repository: Error in GetProductsByCategory for category: {CategoryId}", categoryId);
                throw;
            }
        }
    }
}

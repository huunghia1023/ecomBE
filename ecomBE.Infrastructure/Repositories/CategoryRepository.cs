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
    public class CategoryRepository : ICategoryRepository
    {
        private readonly AppDbContext _context;
        private readonly ILogger<CategoryRepository> _logger;

        public CategoryRepository(AppDbContext context, ILogger<CategoryRepository> logger)
        {
            _context = context;
            _logger = logger;
        }

        /// <summary>
        /// Retrieves categories with hierarchical relationships
        /// Returns results with parent and children relationships included
        /// </summary>
        public async Task<List<Category>> GetCategories()
        {
            _logger.LogDebug("Repository: GetCategories");

            try
            {
                var query = _context.Categories
                    .Include(c => c.ParentCategory)
                    .Include(c => c.Children)
                    .AsQueryable();
                List<Category> data = await query.ToListAsync();

                _logger.LogInformation("Repository: Retrieved {DataCount} categories", 
                    data.Count);

                return data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Repository: Error in GetCategories");
                throw;
            }
        }

        /// <summary>
        /// Creates a new category with proper ID generation and timestamp setup
        /// Persists the category to database and returns the saved entity
        /// Includes parent and children relationships for complete category mapping
        /// </summary>
        public async Task<Category> AddCategory(Category category)
        {
            _logger.LogInformation("Repository: Adding category {CategoryName}", category.Name);

            try
            {
                category.Id = Guid.NewGuid();

                _context.Categories.Add(category);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Repository: Category saved successfully: {CategoryId}", category.Id);

                // Return the category with includes for proper mapping
                return await _context.Categories
                    .Include(c => c.ParentCategory)
                    .Include(c => c.Children)
                    .FirstOrDefaultAsync(c => c.Id == category.Id) ?? category;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Repository: Error adding category {CategoryName}", category.Name);
                throw;
            }
        }

        /// <summary>
        /// Retrieves a specific category by ID with full hierarchical information
        /// Includes both parent category and children relationships in the result
        /// Returns null if category is not found in the system
        /// </summary>
        public async Task<Category?> GetCategoryById(Guid id)
        {
            _logger.LogDebug("Repository: Getting category by ID: {CategoryId}", id);

            try
            {
                var category = await _context.Categories
                    .Include(c => c.ParentCategory)
                    .Include(c => c.Children)
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (category != null)
                {
                    _logger.LogDebug("Repository: Found category: {CategoryName}", category.Name);
                }
                else
                {
                    _logger.LogDebug("Repository: Category not found: {CategoryId}", id);
                }

                return category;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Repository: Error getting category by ID: {CategoryId}", id);
                throw;
            }
        }

        /// <summary>
        /// Validates that a category slug is unique across the entire category system
        /// Optionally excludes a specific category ID for update scenarios
        /// Returns true if slug is available, false if already in use
        /// </summary>
        public async Task<bool> IsSlugUniqueAsync(string slug, Guid? excludeCategoryId = null)
        {
            _logger.LogDebug("Repository: Checking slug uniqueness: {Slug}", slug);

            try
            {
                var query = _context.Categories.Where(c => c.Slug == slug);

                if (excludeCategoryId.HasValue)
                {
                    query = query.Where(c => c.Id != excludeCategoryId.Value);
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
    }
}
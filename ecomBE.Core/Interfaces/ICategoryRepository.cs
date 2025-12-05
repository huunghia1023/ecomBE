using ecomBE.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ecomBE.Core.Interfaces
{
    public interface ICategoryRepository
    {
        /// <summary>
        /// Retrieves categories from database with hierarchical relationships
        /// Returns category list
        /// </summary>
        Task<List<Category>> GetCategories();

        /// <summary>
        /// Persists a new category entity to the database with proper relationships
        /// Sets up category ID and maintains parent-child hierarchy integrity
        /// Returns the saved category with all navigation properties loaded
        /// </summary>
        Task<Category> AddCategory(Category category);

        /// <summary>
        /// Retrieves a specific category by ID with full hierarchical information
        /// Includes parent category and children relationships in the result
        /// Returns null if category is not found in the database
        /// </summary>
        Task<Category?> GetCategoryById(Guid id);

        /// <summary>
        /// Validates that a category slug is unique across the category system
        /// Optionally excludes a specific category ID for update scenarios  
        /// Returns true if slug is available for use, false if already taken
        /// </summary>
        Task<bool> IsSlugUniqueAsync(string slug, Guid? excludeCategoryId = null);
    }
}
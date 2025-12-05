using ecomBE.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ecomBE.Application.Interfaces
{
    public interface ICategoryService
    {
        /// <summary>
        /// Retrieves a filtered and paginated list of categories with hierarchical data
        /// Returns standardized response with category data and total count
        /// </summary>
        Task<ListItemResponse<CategoryDTO>> GetCategories();

        /// <summary>
        /// Creates a new category after validating business rules and relationships
        /// Ensures slug uniqueness and validates parent category existence
        /// Returns the created category DTO with proper hierarchy information
        /// </summary>
        Task<CategoryDTO> AddCategory(CreateCategoryDTO createCategoryDto);

        /// <summary>
        /// Retrieves a specific category by ID with complete hierarchical information
        /// Includes parent category and children relationships in the response
        /// Returns null if the category is not found in the system
        /// </summary>
        Task<CategoryDTO?> GetCategoryById(Guid id);
    }
}
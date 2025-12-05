using AutoMapper;
using ecomBE.Application.DTOs;
using ecomBE.Application.Interfaces;
using ecomBE.Core.Entities;
using ecomBE.Core.Interfaces;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ecomBE.Application.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly ICategoryRepository _categoryRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<CategoryService> _logger;

        public CategoryService(ICategoryRepository categoryRepository, IMapper mapper, ILogger<CategoryService> logger)
        {
            _categoryRepository = categoryRepository;
            _mapper = mapper;
            _logger = logger;
        }

        /// <summary>
        /// Retrieves categories with hierarchical relationships
        /// Maps category entities to DTOs preserving parent-child relationships
        /// </summary>
        public async Task<ListItemResponse<CategoryDTO>> GetCategories()
        {
            _logger.LogInformation("Getting categories");

            try
            {
                var categories = await _categoryRepository.GetCategories();

                var categoryDtos = _mapper.Map<List<CategoryDTO>>(categories);
                
                _logger.LogInformation("Retrieved {CategoryCount} categories", 
                    categoryDtos.Count);

                return new ListItemResponse<CategoryDTO>
                {
                    Data = categoryDtos,
                    TotalCount = categoryDtos.Count
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting categories");
                throw;
            }
        }

        /// <summary>
        /// Creates a new category after validating business rules and relationships
        /// Ensures slug uniqueness and validates parent category existence if provided
        /// Maps DTO to entity, persists to database with proper hierarchy setup
        /// </summary>
        public async Task<CategoryDTO> AddCategory(CreateCategoryDTO createCategoryDto)
        {
            _logger.LogInformation("Creating category: {CategoryName} with slug: {Slug}", 
                createCategoryDto.Name, createCategoryDto.Slug);

            try
            {
                // Validate slug uniqueness
                var isSlugUnique = await _categoryRepository.IsSlugUniqueAsync(createCategoryDto.Slug);
                if (!isSlugUnique)
                {
                    _logger.LogWarning("Duplicate slug attempted: {Slug}", createCategoryDto.Slug);
                    throw new InvalidOperationException($"A category with slug '{createCategoryDto.Slug}' already exists.");
                }

                // Validate parent category exists if provided
                if (createCategoryDto.ParentCategoryId.HasValue)
                {
                    var parentExists = await _categoryRepository.GetCategoryById(createCategoryDto.ParentCategoryId.Value);
                    if (parentExists == null)
                    {
                        _logger.LogWarning("Invalid parent category ID: {ParentId}", createCategoryDto.ParentCategoryId);
                        throw new InvalidOperationException($"Parent category with ID '{createCategoryDto.ParentCategoryId}' does not exist.");
                    }
                }

                // Map CreateCategoryDTO to Category entity
                var category = _mapper.Map<Category>(createCategoryDto);

                // Add the category
                var addedCategory = await _categoryRepository.AddCategory(category);

                _logger.LogInformation("Successfully created category: {CategoryId} - {CategoryName}", 
                    addedCategory.Id, addedCategory.Name);

                // Map back to CategoryDTO and return
                return _mapper.Map<CategoryDTO>(addedCategory);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating category: {CategoryName}", createCategoryDto.Name);
                throw;
            }
        }

        /// <summary>
        /// Retrieves a specific category by ID with full hierarchical information
        /// Includes parent category and children relationships in the result
        /// Returns null if category is not found in the system
        /// </summary>
        public async Task<CategoryDTO?> GetCategoryById(Guid id)
        {
            _logger.LogInformation("Getting category by ID: {CategoryId}", id);

            try
            {
                var category = await _categoryRepository.GetCategoryById(id);
                
                if (category == null)
                {
                    _logger.LogWarning("Category not found: {CategoryId}", id);
                    return null;
                }

                _logger.LogInformation("Found category: {CategoryName}", category.Name);
                return _mapper.Map<CategoryDTO>(category);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting category by ID: {CategoryId}", id);
                throw;
            }
        }
    }
}
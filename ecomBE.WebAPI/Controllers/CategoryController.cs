using ecomBE.Application.DTOs;
using ecomBE.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ecomBE.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly ICategoryService _categoryService;
        private readonly ILogger<CategoryController> _logger;

        public CategoryController(ICategoryService categoryService, ILogger<CategoryController> logger)
        {
            _categoryService = categoryService;
            _logger = logger;
        }

        /// <summary>
        /// Retrieves a paginated list of categories with hierarchical relationships
        /// Returns categories with their parent and children information
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            _logger.LogInformation("API: GetCategories called");

            try
            {
                var response = await _categoryService.GetCategories();
                if (response == null)
                {
                    _logger.LogWarning("GetCategories returned null");
                    return NotFound();
                }

                _logger.LogInformation("API: GetCategories returning {Count} categories", response.Data.Count);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "API: Error in GetCategories");
                return StatusCode(500, new { message = "An error occurred while retrieving categories." });
            }
        }

        /// <summary>
        /// Retrieves a specific category by its unique identifier
        /// Includes parent category and children relationships in response
        /// Returns 404 if category is not found in the system
        /// </summary>
        [HttpGet("{id:guid}")]
        public async Task<IActionResult> GetCategoryById(Guid id)
        {
            _logger.LogInformation("API: GetCategoryById called for {CategoryId}", id);

            try
            {
                var category = await _categoryService.GetCategoryById(id);
                if (category == null)
                {
                    _logger.LogWarning("API: Category not found: {CategoryId}", id);
                    return NotFound(new { message = $"Category with ID '{id}' not found." });
                }

                _logger.LogInformation("API: Found category: {CategoryName}", category.Name);
                return Ok(category);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "API: Error in GetCategoryById for {CategoryId}", id);
                return StatusCode(500, new { message = "An error occurred while retrieving the category." });
            }
        }

        /// <summary>
        /// Creates a new category with optional parent-child relationships
        /// Validates slug uniqueness and parent category existence
        /// Returns the created category with generated ID and hierarchy info
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> AddCategory([FromBody] CreateCategoryDTO createCategoryDto)
        {
            _logger.LogInformation("API: AddCategory called for {CategoryName}", createCategoryDto?.Name);

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("API: AddCategory called with invalid model state");
                return BadRequest(ModelState);
            }

            try
            {
                var result = await _categoryService.AddCategory(createCategoryDto);
                _logger.LogInformation("API: Category created successfully: {CategoryId}", result.Id);
                return CreatedAtAction(nameof(GetCategoryById), new { id = result.Id }, result);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning("API: Business rule violation in AddCategory: {Message}", ex.Message);
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "API: Error in AddCategory");
                return StatusCode(500, new { message = "An error occurred while creating the category.", details = ex.Message });
            }
        }
    }
}
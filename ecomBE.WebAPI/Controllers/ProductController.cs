using ecomBE.Application.DTOs;
using ecomBE.Application.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace ecomBE.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;
        private readonly ILogger<ProductController> _logger;

        public ProductController(IProductService productService, ILogger<ProductController> logger)
        {
            _productService = productService;
            _logger = logger;
        }

        /// <summary>
        /// Retrieves a paginated list of products with optional filtering and sorting
        /// Supports keyword search, custom filters, and pagination parameters
        /// Returns standardized response format with data and total count
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetProducts([FromQuery] ListItemRequest request)
        {
            _logger.LogInformation("API: GetProducts called");

            try
            {
                var response = await _productService.GetProducts(request);
                if (response == null)
                {
                    _logger.LogWarning("GetProducts returned null");
                    return NotFound();
                }

                _logger.LogInformation("API: GetProducts returning {Count} products", response.Data.Count);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "API: Error in GetProducts");
                return StatusCode(500, new { message = "An error occurred while retrieving products." });
            }
        }

        /// <summary>
        /// Creates a new product with variants and images in the system
        /// Validates input data using model validation attributes
        /// Returns the created product with generated IDs and timestamps
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> AddProduct([FromBody] CreateProductDTO createProductDto)
        {
            _logger.LogInformation("API: AddProduct called for {ProductName}", createProductDto?.Name);

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("API: AddProduct called with invalid model state");
                return BadRequest(ModelState);
            }

            try
            {
                var result = await _productService.AddProduct(createProductDto);
                _logger.LogInformation("API: Product created successfully: {ProductId}", result.Id);
                return CreatedAtAction(nameof(GetProducts), new { id = result.Id }, result);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning("API: Business rule violation in AddProduct: {Message}", ex.Message);
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "API: Error in AddProduct");
                return StatusCode(500, new { message = "An error occurred while creating the product.", details = ex.Message });
            }
        }

        /// <summary>
        /// Retrieves a paginated list of products for a specific category
        /// Supports keyword search, sorting, and pagination parameters
        /// Returns standardized response format with data and total count
        /// </summary>
        [HttpGet("category/{categoryId}")]
        [ProducesResponseType(typeof(ListItemResponse<ProductDTO>), StatusCodes.Status200OK)]
        [ProducesResponseType(StatusCodes.Status400BadRequest)]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(StatusCodes.Status500InternalServerError)]
        public async Task<IActionResult> GetProductsByCategory(
            [FromRoute] Guid categoryId,
            [FromQuery] ListItemRequest request)
        {
            _logger.LogInformation("API: GetProductsByCategory called for category: {CategoryId}", categoryId);

            if (categoryId == Guid.Empty)
            {
                _logger.LogWarning("API: GetProductsByCategory called with empty category ID");
                return BadRequest(new { message = "Category ID is required and cannot be empty." });
            }

            if (!ModelState.IsValid)
            {
                _logger.LogWarning("API: GetProductsByCategory called with invalid model state");
                return BadRequest(ModelState);
            }

            try
            {
                var response = await _productService.GetProductsByCategory(categoryId, request);
                
                if (response == null)
                {
                    _logger.LogWarning("GetProductsByCategory returned null for category: {CategoryId}", categoryId);
                    return NotFound(new { message = $"No products found for category: {categoryId}" });
                }

                _logger.LogInformation("API: GetProductsByCategory returning {Count} products for category: {CategoryId}", 
                    response.Data.Count, categoryId);
                
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "API: Error in GetProductsByCategory for category: {CategoryId}", categoryId);
                return StatusCode(500, new { message = "An error occurred while retrieving products for the category." });
            }
        }
    }
}

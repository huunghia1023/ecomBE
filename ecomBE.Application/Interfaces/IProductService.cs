using ecomBE.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ecomBE.Application.Interfaces
{
    public interface IProductService
    {
        /// <summary>
        /// Retrieves a filtered and paginated list of products from the system
        /// Supports keyword search, custom filters, sorting, and pagination parameters
        /// Returns standardized response containing product data and total count
        /// </summary>
        Task<ListItemResponse<ProductDTO>> GetProducts(ListItemRequest request);

        /// <summary>
        /// Creates a new product with variants and images after validation
        /// Validates business rules including slug uniqueness constraints
        /// Returns the created product DTO with generated IDs and timestamps
        /// </summary>
        Task<ProductDTO> AddProduct(CreateProductDTO createProductDto);

        /// <summary>
        /// Retrieves a filtered and paginated list of products by category ID
        /// Supports keyword search, sorting, and pagination parameters for category-specific products
        /// Returns standardized response containing product data and total count
        /// </summary>
        Task<ListItemResponse<ProductDTO>> GetProductsByCategory(Guid categoryId, ListItemRequest request);
    }
}

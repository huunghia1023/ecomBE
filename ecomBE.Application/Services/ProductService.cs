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
    public class ProductService: IProductService
    {
        private readonly IProductRepository _productRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<ProductService> _logger;

        public ProductService(IProductRepository productRepository, IMapper mapper, ILogger<ProductService> logger)
        {
            _productRepository = productRepository;
            _mapper = mapper;
            _logger = logger;
        }

        /// <summary>
        /// Retrieves filtered and paginated products from the repository
        /// Applies search, filtering, sorting and pagination logic through repository
        /// Maps product entities to DTOs using AutoMapper for clean API response
        /// </summary>
        public async Task<ListItemResponse<ProductDTO>> GetProducts(ListItemRequest request)
        {
            _logger.LogInformation("Getting products with keyword: {Keyword}, Page: {PageNumber}, Size: {PageSize}", 
                request.Keyword, request.PageNumber, request.PageSize);

            try
            {
                var filter = request.Filter?.Select(f => (f.FilterType ?? string.Empty, f.FilterValue ?? string.Empty)).ToList() ?? new List<(string, string)>();
                var (products, totalCount) = await _productRepository.GetProducts(request.Keyword, request.SortBy, request.IsDescending, request.PageNumber, request.PageSize, filter);

                var productDtos = _mapper.Map<List<ProductDTO>>(products);
                
                _logger.LogInformation("Retrieved {ProductCount} products out of {TotalCount} total", 
                    productDtos.Count, totalCount);

                return new ListItemResponse<ProductDTO>
                {
                    Data = productDtos,
                    TotalCount = totalCount
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting products");
                throw;
            }
        }

        /// <summary>
        /// Creates a new product after validating business rules and constraints
        /// Ensures slug uniqueness across all products in the system
        /// Maps DTO to entity, persists to database, and returns mapped result
        /// </summary>
        public async Task<ProductDTO> AddProduct(CreateProductDTO createProductDto)
        {
            _logger.LogInformation("Creating product: {ProductName} with slug: {Slug}", 
                createProductDto.Name, createProductDto.Slug);

            try
            {
                // Validate slug uniqueness
                var isSlugUnique = await _productRepository.IsSlugUniqueAsync(createProductDto.Slug);
                if (!isSlugUnique)
                {
                    _logger.LogWarning("Duplicate slug attempted: {Slug}", createProductDto.Slug);
                    throw new InvalidOperationException($"A product with slug '{createProductDto.Slug}' already exists.");
                }

                // Map CreateProductDTO to Product entity
                var product = _mapper.Map<Product>(createProductDto);

                // Add the product
                var addedProduct = await _productRepository.AddProduct(product);

                _logger.LogInformation("Successfully created product: {ProductId} - {ProductName}", 
                    addedProduct.Id, addedProduct.Name);

                // Map back to ProductDTO and return
                return _mapper.Map<ProductDTO>(addedProduct);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating product: {ProductName}", createProductDto.Name);
                throw;
            }
        }

        /// <summary>
        /// Retrieves filtered and paginated products by category ID from the repository
        /// Applies search, sorting and pagination logic for category-specific products
        /// Maps product entities to DTOs using AutoMapper for clean API response
        /// </summary>
        public async Task<ListItemResponse<ProductDTO>> GetProductsByCategory(Guid categoryId, ListItemRequest request)
        {
            _logger.LogInformation("Getting products for category: {CategoryId} with keyword: {Keyword}, Page: {PageNumber}, Size: {PageSize}", 
                categoryId, request.Keyword, request.PageNumber, request.PageSize);

            try
            {
                var (products, totalCount) = await _productRepository.GetProductsByCategory(
                    categoryId, 
                    request.Keyword, 
                    request.SortBy, 
                    request.IsDescending, 
                    request.PageNumber, 
                    request.PageSize);

                var productDtos = _mapper.Map<List<ProductDTO>>(products);
                
                _logger.LogInformation("Retrieved {ProductCount} products for category {CategoryId} out of {TotalCount} total", 
                    productDtos.Count, categoryId, totalCount);

                return new ListItemResponse<ProductDTO>
                {
                    Data = productDtos,
                    TotalCount = totalCount
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting products for category: {CategoryId}", categoryId);
                throw;
            }
        }
    }
}

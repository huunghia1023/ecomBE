using ecomBE.Application.DTOs;
using ecomBE.Core.Entities;

namespace ecomBE.Tests.Builders
{
    /// <summary>
    /// Builder pattern for creating test data for ProductDTO objects
    /// </summary>
    public class ProductDTOBuilder
    {
        private ProductDTO _product;

        public ProductDTOBuilder()
        {
            _product = new ProductDTO
            {
                Id = Guid.NewGuid(),
                Name = "Default Test Product",
                Slug = "default-test-product",
                Description = "Default test description",
                BasePrice = 99.99m,
                Currency = "USD",
                Status = "Active"
            };
        }

        public ProductDTOBuilder WithId(Guid id)
        {
            _product.Id = id;
            return this;
        }

        public ProductDTOBuilder WithName(string name)
        {
            _product.Name = name;
            return this;
        }

        public ProductDTOBuilder WithSlug(string slug)
        {
            _product.Slug = slug;
            return this;
        }

        public ProductDTOBuilder WithDescription(string? description)
        {
            _product.Description = description;
            return this;
        }

        public ProductDTOBuilder WithBasePrice(decimal basePrice)
        {
            _product.BasePrice = basePrice;
            return this;
        }

        public ProductDTOBuilder WithCurrency(string currency)
        {
            _product.Currency = currency;
            return this;
        }

        public ProductDTOBuilder WithStatus(string status)
        {
            _product.Status = status;
            return this;
        }

        public ProductDTOBuilder WithCategoryId(Guid? categoryId)
        {
            _product.CategoryId = categoryId;
            return this;
        }

        public ProductDTOBuilder WithCategory(CategoryDTO? category)
        {
            _product.Category = category;
            return this;
        }

        public ProductDTOBuilder WithVariants(ICollection<ProductVariantDTO> variants)
        {
            _product.Variants = variants;
            return this;
        }

        public ProductDTOBuilder WithImages(ICollection<ProductImageDTO> images)
        {
            _product.Images = images;
            return this;
        }

        public ProductDTO Build()
        {
            return _product;
        }

        public static ProductDTOBuilder Create() => new ProductDTOBuilder();
    }

    /// <summary>
    /// Builder pattern for creating test data for CreateProductDTO objects
    /// </summary>
    public class CreateProductDTOBuilder
    {
        private CreateProductDTO _createProduct;

        public CreateProductDTOBuilder()
        {
            _createProduct = new CreateProductDTO
            {
                Name = "Default Test Product",
                Slug = "default-test-product",
                Description = "Default test description",
                BasePrice = 99.99m,
                Currency = "USD",
                Status = "Active"
            };
        }

        public CreateProductDTOBuilder WithName(string name)
        {
            _createProduct.Name = name;
            return this;
        }

        public CreateProductDTOBuilder WithSlug(string slug)
        {
            _createProduct.Slug = slug;
            return this;
        }

        public CreateProductDTOBuilder WithDescription(string? description)
        {
            _createProduct.Description = description;
            return this;
        }

        public CreateProductDTOBuilder WithBasePrice(decimal basePrice)
        {
            _createProduct.BasePrice = basePrice;
            return this;
        }

        public CreateProductDTOBuilder WithCurrency(string currency)
        {
            _createProduct.Currency = currency;
            return this;
        }

        public CreateProductDTOBuilder WithStatus(string status)
        {
            _createProduct.Status = status;
            return this;
        }

        public CreateProductDTOBuilder WithCategoryId(Guid? categoryId)
        {
            _createProduct.CategoryId = categoryId;
            return this;
        }

        public CreateProductDTOBuilder WithImages(ICollection<CreateProductImageDTO> images)
        {
            _createProduct.Images = images;
            return this;
        }

        public CreateProductDTOBuilder WithVariants(ICollection<CreateProductVariantDTO> variants)
        {
            _createProduct.Variants = variants;
            return this;
        }

        public CreateProductDTO Build()
        {
            return _createProduct;
        }

        public static CreateProductDTOBuilder Create() => new CreateProductDTOBuilder();
    }

    /// <summary>
    /// Builder pattern for creating test data for ListItemRequest objects
    /// </summary>
    public class ListItemRequestBuilder
    {
        private ListItemRequest _request;

        public ListItemRequestBuilder()
        {
            _request = new ListItemRequest
            {
                PageNumber = 1,
                PageSize = 10,
                IsDescending = false
            };
        }

        public ListItemRequestBuilder WithPageNumber(int pageNumber)
        {
            _request.PageNumber = pageNumber;
            return this;
        }

        public ListItemRequestBuilder WithPageSize(int pageSize)
        {
            _request.PageSize = pageSize;
            return this;
        }

        public ListItemRequestBuilder WithKeyword(string? keyword)
        {
            _request.Keyword = keyword;
            return this;
        }

        public ListItemRequestBuilder WithSortBy(string? sortBy)
        {
            _request.SortBy = sortBy;
            return this;
        }

        public ListItemRequestBuilder WithIsDescending(bool isDescending)
        {
            _request.IsDescending = isDescending;
            return this;
        }

        public ListItemRequestBuilder WithFilter(List<FilterItemRequest>? filter)
        {
            _request.Filter = filter;
            return this;
        }

        public ListItemRequest Build()
        {
            return _request;
        }

        public static ListItemRequestBuilder Create() => new ListItemRequestBuilder();
    }

    /// <summary>
    /// Builder pattern for creating test data for Product entities
    /// </summary>
    public class ProductEntityBuilder
    {
        private Product _product;

        public ProductEntityBuilder()
        {
            _product = new Product
            {
                Id = Guid.NewGuid(),
                Name = "Default Test Product",
                Slug = "default-test-product",
                Description = "Default test description",
                BasePrice = 99.99m,
                Currency = "USD",
                Status = "Active",
                IsDeleted = false,
                CreatedAt = DateTimeOffset.UtcNow,
                UpdatedAt = DateTimeOffset.UtcNow,
                RowVersion = Array.Empty<byte>(),
                Variants = new List<ProductVariant>(),
                Images = new List<ProductImage>()
            };
        }

        public ProductEntityBuilder WithId(Guid id)
        {
            _product.Id = id;
            return this;
        }

        public ProductEntityBuilder WithName(string name)
        {
            _product.Name = name;
            return this;
        }

        public ProductEntityBuilder WithSlug(string slug)
        {
            _product.Slug = slug;
            return this;
        }

        public ProductEntityBuilder WithDescription(string? description)
        {
            _product.Description = description;
            return this;
        }

        public ProductEntityBuilder WithBasePrice(decimal basePrice)
        {
            _product.BasePrice = basePrice;
            return this;
        }

        public ProductEntityBuilder WithCurrency(string currency)
        {
            _product.Currency = currency;
            return this;
        }

        public ProductEntityBuilder WithStatus(string status)
        {
            _product.Status = status;
            return this;
        }

        public ProductEntityBuilder WithCategoryId(Guid? categoryId)
        {
            _product.CategoryId = categoryId;
            return this;
        }

        public ProductEntityBuilder WithVariants(ICollection<ProductVariant> variants)
        {
            _product.Variants = variants;
            return this;
        }

        public ProductEntityBuilder WithImages(ICollection<ProductImage> images)
        {
            _product.Images = images;
            return this;
        }

        public ProductEntityBuilder WithCreatedAt(DateTimeOffset createdAt)
        {
            _product.CreatedAt = createdAt;
            return this;
        }

        public ProductEntityBuilder WithUpdatedAt(DateTimeOffset updatedAt)
        {
            _product.UpdatedAt = updatedAt;
            return this;
        }

        public Product Build()
        {
            return _product;
        }

        public static ProductEntityBuilder Create() => new ProductEntityBuilder();
    }
}
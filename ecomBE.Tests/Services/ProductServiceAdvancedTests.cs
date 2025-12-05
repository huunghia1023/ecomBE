using AutoMapper;
using ecomBE.Application.DTOs;
using ecomBE.Application.Services;
using ecomBE.Core.Entities;
using ecomBE.Core.Interfaces;
using ecomBE.Tests.Builders;
using FluentAssertions;
using Microsoft.Extensions.Logging;
using Moq;

namespace ecomBE.Tests.Services
{
    /// <summary>
    /// Advanced unit tests for ProductService focusing on business logic, edge cases, and integration scenarios
    /// </summary>
    public class ProductServiceAdvancedTests
    {
        private readonly Mock<IProductRepository> _mockProductRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly Mock<ILogger<ProductService>> _mockLogger;
        private readonly ProductService _productService;

        public ProductServiceAdvancedTests()
        {
            _mockProductRepository = new Mock<IProductRepository>();
            _mockMapper = new Mock<IMapper>();
            _mockLogger = new Mock<ILogger<ProductService>>();
            _productService = new ProductService(_mockProductRepository.Object, _mockMapper.Object, _mockLogger.Object);
        }

        #region Complex GetProducts Scenarios

        [Fact]
        public async Task GetProducts_WithLargeDataset_HandlesPerformanceCorrectly()
        {
            // Arrange
            var request = ListItemRequestBuilder.Create()
                .WithPageNumber(100)
                .WithPageSize(50)
                .Build();

            var mockProducts = GenerateLargeProductList(50);
            var mappedDtos = GenerateLargeProductDtoList(50);

            _mockProductRepository
                .Setup(x => x.GetProducts(It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<(string, string)>>()))
                .ReturnsAsync((mockProducts, 5000));

            _mockMapper
                .Setup(x => x.Map<List<ProductDTO>>(It.IsAny<List<Product>>()))
                .Returns(mappedDtos);

            // Act
            var result = await _productService.GetProducts(request);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().HaveCount(50);
            result.TotalCount.Should().Be(5000);

            // Verify correct pagination parameters were passed
            _mockProductRepository.Verify(x => x.GetProducts(
                It.IsAny<string?>(),
                It.IsAny<string?>(),
                It.IsAny<bool>(),
                100, // pageNumber
                50,  // pageSize
                It.IsAny<List<(string, string)>>()), Times.Once);
        }

        [Fact]
        public async Task GetProducts_WithComplexFiltering_ProcessesAllFilterTypes()
        {
            // Arrange
            var request = ListItemRequestBuilder.Create()
                .WithFilter(new List<FilterItemRequest>
                {
                    new FilterItemRequest { FilterType = "name", FilterValue = "Electronics" },
                    new FilterItemRequest { FilterType = "basePrice", FilterValue = "100.00" },
                    new FilterItemRequest { FilterType = "category", FilterValue = "Laptops" },
                    new FilterItemRequest { FilterType = "status", FilterValue = "Active" }
                })
                .Build();

            _mockProductRepository
                .Setup(x => x.GetProducts(It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<(string, string)>>()))
                .ReturnsAsync((new List<Product>(), 0));

            _mockMapper
                .Setup(x => x.Map<List<ProductDTO>>(It.IsAny<List<Product>>()))
                .Returns(new List<ProductDTO>());

            // Act
            await _productService.GetProducts(request);

            // Assert
            _mockProductRepository.Verify(x => x.GetProducts(
                It.IsAny<string?>(),
                It.IsAny<string?>(),
                It.IsAny<bool>(),
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.Is<List<(string, string)>>(filters => 
                    filters.Count == 4 &&
                    filters.Any(f => f.Item1 == "name" && f.Item2 == "Electronics") &&
                    filters.Any(f => f.Item1 == "basePrice" && f.Item2 == "100.00") &&
                    filters.Any(f => f.Item1 == "category" && f.Item2 == "Laptops") &&
                    filters.Any(f => f.Item1 == "status" && f.Item2 == "Active"))), Times.Once);
        }

        [Fact]
        public async Task GetProducts_WithSpecialCharactersInKeyword_HandlesCorrectly()
        {
            // Arrange
            var request = ListItemRequestBuilder.Create()
                .WithKeyword("Product's & Company's \"Special\" Characters")
                .Build();

            _mockProductRepository
                .Setup(x => x.GetProducts(It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<(string, string)>>()))
                .ReturnsAsync((new List<Product>(), 0));

            _mockMapper
                .Setup(x => x.Map<List<ProductDTO>>(It.IsAny<List<Product>>()))
                .Returns(new List<ProductDTO>());

            // Act
            await _productService.GetProducts(request);

            // Assert
            _mockProductRepository.Verify(x => x.GetProducts(
                "Product's & Company's \"Special\" Characters",
                It.IsAny<string?>(),
                It.IsAny<bool>(),
                It.IsAny<int>(),
                It.IsAny<int>(),
                It.IsAny<List<(string, string)>>()), Times.Once);
        }

        #endregion

        #region Advanced AddProduct Scenarios

        [Fact]
        public async Task AddProduct_WithComplexProductData_ProcessesAllFieldsCorrectly()
        {
            // Arrange
            var categoryId = Guid.NewGuid();
            var createProductDto = CreateProductDTOBuilder.Create()
                .WithName("Gaming Laptop Pro Max")
                .WithSlug("gaming-laptop-pro-max")
                .WithDescription("High-performance gaming laptop with RTX graphics and advanced cooling system")
                .WithBasePrice(2499.99m)
                .WithCurrency("EUR")
                .WithStatus("Active")
                .WithCategoryId(categoryId)
                .WithImages(new List<CreateProductImageDTO>
                {
                    new CreateProductImageDTO { Url = "https://example.com/image1.jpg", MimeType = "image/jpeg", SortOrder = 1 },
                    new CreateProductImageDTO { Url = "https://example.com/image2.png", MimeType = "image/png", SortOrder = 2 }
                })
                .WithVariants(new List<CreateProductVariantDTO>
                {
                    new CreateProductVariantDTO { SKU = "GLPM-16GB-512GB", AdditionalPrice = 0m, StockQuantity = 50, AttributesJson = "{\"RAM\":\"16GB\",\"Storage\":\"512GB\"}" },
                    new CreateProductVariantDTO { SKU = "GLPM-32GB-1TB", AdditionalPrice = 500m, StockQuantity = 25, AttributesJson = "{\"RAM\":\"32GB\",\"Storage\":\"1TB\"}" }
                })
                .Build();

            var mappedProduct = ProductEntityBuilder.Create()
                .WithName(createProductDto.Name)
                .WithSlug(createProductDto.Slug)
                .WithDescription(createProductDto.Description)
                .WithBasePrice(createProductDto.BasePrice)
                .WithCurrency(createProductDto.Currency)
                .WithStatus(createProductDto.Status)
                .WithCategoryId(categoryId)
                .Build();

            var savedProduct = ProductEntityBuilder.Create()
                .WithId(Guid.NewGuid())
                .WithName(createProductDto.Name)
                .WithSlug(createProductDto.Slug)
                .WithDescription(createProductDto.Description)
                .WithBasePrice(createProductDto.BasePrice)
                .WithCurrency(createProductDto.Currency)
                .WithStatus(createProductDto.Status)
                .WithCategoryId(categoryId)
                .Build();

            var expectedProductDto = ProductDTOBuilder.Create()
                .WithId(savedProduct.Id)
                .WithName(savedProduct.Name)
                .WithSlug(savedProduct.Slug)
                .WithDescription(savedProduct.Description)
                .WithBasePrice(savedProduct.BasePrice)
                .WithCurrency(savedProduct.Currency)
                .WithStatus(savedProduct.Status)
                .WithCategoryId(categoryId)
                .Build();

            _mockProductRepository
                .Setup(x => x.IsSlugUniqueAsync(createProductDto.Slug, null))
                .ReturnsAsync(true);

            _mockMapper
                .Setup(x => x.Map<Product>(createProductDto))
                .Returns(mappedProduct);

            _mockProductRepository
                .Setup(x => x.AddProduct(It.IsAny<Product>()))
                .ReturnsAsync(savedProduct);

            _mockMapper
                .Setup(x => x.Map<ProductDTO>(savedProduct))
                .Returns(expectedProductDto);

            // Act
            var result = await _productService.AddProduct(createProductDto);

            // Assert
            result.Should().NotBeNull();
            result.Should().BeEquivalentTo(expectedProductDto);

            // Verify that all the complex data was processed
            _mockMapper.Verify(x => x.Map<Product>(It.Is<CreateProductDTO>(dto => 
                dto.Name == createProductDto.Name &&
                dto.Slug == createProductDto.Slug &&
                dto.Description == createProductDto.Description &&
                dto.BasePrice == createProductDto.BasePrice &&
                dto.Currency == createProductDto.Currency &&
                dto.Status == createProductDto.Status &&
                dto.CategoryId == categoryId &&
                dto.Images.Count == 2 &&
                dto.Variants.Count == 2)), Times.Once);
        }

        [Theory]
        [InlineData("SLUG-WITH-UPPERCASE")]
        [InlineData("slug-with-numbers-123")]
        [InlineData("slug_with_underscores")]
        [InlineData("slug.with.dots")]
        [InlineData("very-very-very-long-slug-that-exceeds-normal-length-but-should-still-be-processed-correctly")]
        public async Task AddProduct_WithVariousSlugFormats_HandlesAllFormatsCorrectly(string slug)
        {
            // Arrange
            var createProductDto = CreateProductDTOBuilder.Create()
                .WithSlug(slug)
                .Build();

            var mappedProduct = ProductEntityBuilder.Create().WithSlug(slug).Build();
            var savedProduct = ProductEntityBuilder.Create().WithSlug(slug).Build();

            _mockProductRepository
                .Setup(x => x.IsSlugUniqueAsync(slug, null))
                .ReturnsAsync(true);

            _mockMapper.Setup(x => x.Map<Product>(It.IsAny<CreateProductDTO>())).Returns(mappedProduct);
            _mockProductRepository.Setup(x => x.AddProduct(It.IsAny<Product>())).ReturnsAsync(savedProduct);
            _mockMapper.Setup(x => x.Map<ProductDTO>(It.IsAny<Product>())).Returns(ProductDTOBuilder.Create().WithSlug(slug).Build());

            // Act
            var result = await _productService.AddProduct(createProductDto);

            // Assert
            result.Should().NotBeNull();
            result.Slug.Should().Be(slug);
            _mockProductRepository.Verify(x => x.IsSlugUniqueAsync(slug, null), Times.Once);
        }

        [Theory]
        [InlineData(0.01)] // Minimum price
        [InlineData(999999.99)] // Very high price
        [InlineData(19.99)] // Typical price with decimals
        public async Task AddProduct_WithDifferentPriceRanges_ProcessesCorrectly(decimal price)
        {
            // Arrange
            var createProductDto = CreateProductDTOBuilder.Create()
                .WithBasePrice(price)
                .Build();

            var mappedProduct = ProductEntityBuilder.Create().WithBasePrice(price).Build();
            var savedProduct = ProductEntityBuilder.Create().WithBasePrice(price).Build();

            _mockProductRepository.Setup(x => x.IsSlugUniqueAsync(It.IsAny<string>(), It.IsAny<Guid?>())).ReturnsAsync(true);
            _mockMapper.Setup(x => x.Map<Product>(It.IsAny<CreateProductDTO>())).Returns(mappedProduct);
            _mockProductRepository.Setup(x => x.AddProduct(It.IsAny<Product>())).ReturnsAsync(savedProduct);
            _mockMapper.Setup(x => x.Map<ProductDTO>(It.IsAny<Product>())).Returns(ProductDTOBuilder.Create().WithBasePrice(price).Build());

            // Act
            var result = await _productService.AddProduct(createProductDto);

            // Assert
            result.Should().NotBeNull();
            result.BasePrice.Should().Be(price);
        }

        [Fact]
        public async Task AddProduct_SlugValidation_CallsRepositoryWithCorrectParameters()
        {
            // Arrange
            var testSlug = "unique-test-slug";
            var createProductDto = CreateProductDTOBuilder.Create()
                .WithSlug(testSlug)
                .Build();

            _mockProductRepository
                .Setup(x => x.IsSlugUniqueAsync(testSlug, null))
                .ReturnsAsync(true);

            _mockMapper
                .Setup(x => x.Map<Product>(It.IsAny<CreateProductDTO>()))
                .Returns(ProductEntityBuilder.Create().Build());

            _mockProductRepository
                .Setup(x => x.AddProduct(It.IsAny<Product>()))
                .ReturnsAsync(ProductEntityBuilder.Create().Build());

            _mockMapper
                .Setup(x => x.Map<ProductDTO>(It.IsAny<Product>()))
                .Returns(ProductDTOBuilder.Create().Build());

            // Act
            await _productService.AddProduct(createProductDto);

            // Assert
            _mockProductRepository.Verify(x => x.IsSlugUniqueAsync(testSlug, null), Times.Once);
            _mockProductRepository.Verify(x => x.IsSlugUniqueAsync(It.IsAny<string>(), It.IsAny<Guid?>()), Times.Once);
        }

        #endregion

        #region Error Handling and Logging

        [Fact]
        public async Task GetProducts_WhenExceptionOccurs_LogsErrorAndRethrows()
        {
            // Arrange
            var request = ListItemRequestBuilder.Create().Build();
            var expectedException = new Exception("Simulated database error");

            _mockProductRepository
                .Setup(x => x.GetProducts(It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<(string, string)>>()))
                .ThrowsAsync(expectedException);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<Exception>(() => _productService.GetProducts(request));

            exception.Should().Be(expectedException);

            // Verify error was logged
            _mockLogger.Verify(
                x => x.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Error getting products")),
                    expectedException,
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.Once);
        }

        [Fact]
        public async Task AddProduct_WhenExceptionOccurs_LogsErrorAndRethrows()
        {
            // Arrange
            var createProductDto = CreateProductDTOBuilder.Create().Build();
            var expectedException = new Exception("Simulated database error");

            _mockProductRepository
                .Setup(x => x.IsSlugUniqueAsync(It.IsAny<string>(), It.IsAny<Guid?>()))
                .ThrowsAsync(expectedException);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<Exception>(() => _productService.AddProduct(createProductDto));

            exception.Should().Be(expectedException);

            // Verify error was logged with product name
            _mockLogger.Verify(
                x => x.Log(
                    LogLevel.Error,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains($"Error creating product: {createProductDto.Name}")),
                    expectedException,
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.Once);
        }

        #endregion

        #region Helper Methods

        private static List<Product> GenerateLargeProductList(int count)
        {
            var products = new List<Product>();
            for (int i = 0; i < count; i++)
            {
                products.Add(ProductEntityBuilder.Create()
                    .WithId(Guid.NewGuid())
                    .WithName($"Product {i}")
                    .WithSlug($"product-{i}")
                    .WithBasePrice(100m + i)
                    .Build());
            }
            return products;
        }

        private static List<ProductDTO> GenerateLargeProductDtoList(int count)
        {
            var products = new List<ProductDTO>();
            for (int i = 0; i < count; i++)
            {
                products.Add(ProductDTOBuilder.Create()
                    .WithId(Guid.NewGuid())
                    .WithName($"Product {i}")
                    .WithSlug($"product-{i}")
                    .WithBasePrice(100m + i)
                    .Build());
            }
            return products;
        }

        #endregion
    }
}
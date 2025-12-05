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
    public class ProductServiceTests
    {
        private readonly Mock<IProductRepository> _mockProductRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly Mock<ILogger<ProductService>> _mockLogger;
        private readonly ProductService _productService;

        public ProductServiceTests()
        {
            _mockProductRepository = new Mock<IProductRepository>();
            _mockMapper = new Mock<IMapper>();
            _mockLogger = new Mock<ILogger<ProductService>>();
            _productService = new ProductService(_mockProductRepository.Object, _mockMapper.Object, _mockLogger.Object);
        }

        #region GetProducts Tests

        [Fact]
        public async Task GetProducts_WithValidRequest_ReturnsProductList()
        {
            // Arrange
            var request = ListItemRequestBuilder.Create()
                .WithPageNumber(1)
                .WithPageSize(10)
                .WithKeyword("laptop")
                .Build();

            var mockProducts = new List<Product>
            {
                ProductEntityBuilder.Create().WithName("Laptop 1").WithSlug("laptop-1").WithBasePrice(999.99m).Build(),
                ProductEntityBuilder.Create().WithName("Laptop 2").WithSlug("laptop-2").WithBasePrice(1299.99m).Build()
            };

            var expectedProductDtos = new List<ProductDTO>
            {
                ProductDTOBuilder.Create().WithName("Laptop 1").WithSlug("laptop-1").WithBasePrice(999.99m).Build(),
                ProductDTOBuilder.Create().WithName("Laptop 2").WithSlug("laptop-2").WithBasePrice(1299.99m).Build()
            };

            _mockProductRepository
                .Setup(x => x.GetProducts(
                    It.IsAny<string?>(),
                    It.IsAny<string?>(),
                    It.IsAny<bool>(),
                    It.IsAny<int>(),
                    It.IsAny<int>(),
                    It.IsAny<List<(string, string)>>()))
                .ReturnsAsync((mockProducts, 2));

            _mockMapper
                .Setup(x => x.Map<List<ProductDTO>>(It.IsAny<List<Product>>()))
                .Returns(expectedProductDtos);

            // Act
            var result = await _productService.GetProducts(request);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().HaveCount(2);
            result.TotalCount.Should().Be(2);
            result.Data.Should().BeEquivalentTo(expectedProductDtos);

            _mockProductRepository.Verify(x => x.GetProducts(
                request.Keyword,
                request.SortBy,
                request.IsDescending,
                request.PageNumber,
                request.PageSize,
                It.IsAny<List<(string, string)>>()), Times.Once);

            _mockMapper.Verify(x => x.Map<List<ProductDTO>>(mockProducts), Times.Once);
        }

        [Fact]
        public async Task GetProducts_WithEmptyResult_ReturnsEmptyList()
        {
            // Arrange
            var request = ListItemRequestBuilder.Create().Build();

            _mockProductRepository
                .Setup(x => x.GetProducts(
                    It.IsAny<string?>(),
                    It.IsAny<string?>(),
                    It.IsAny<bool>(),
                    It.IsAny<int>(),
                    It.IsAny<int>(),
                    It.IsAny<List<(string, string)>>()))
                .ReturnsAsync((new List<Product>(), 0));

            _mockMapper
                .Setup(x => x.Map<List<ProductDTO>>(It.IsAny<List<Product>>()))
                .Returns(new List<ProductDTO>());

            // Act
            var result = await _productService.GetProducts(request);

            // Assert
            result.Should().NotBeNull();
            result.Data.Should().BeEmpty();
            result.TotalCount.Should().Be(0);
        }

        [Fact]
        public async Task GetProducts_WithFilters_PassesFiltersToRepository()
        {
            // Arrange
            var request = ListItemRequestBuilder.Create()
                .WithFilter(new List<FilterItemRequest>
                {
                    new FilterItemRequest { FilterType = "name", FilterValue = "laptop" },
                    new FilterItemRequest { FilterType = "basePrice", FilterValue = "1000" }
                })
                .Build();

            _mockProductRepository
                .Setup(x => x.GetProducts(
                    It.IsAny<string?>(),
                    It.IsAny<string?>(),
                    It.IsAny<bool>(),
                    It.IsAny<int>(),
                    It.IsAny<int>(),
                    It.IsAny<List<(string, string)>>()))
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
                    filters.Count == 2 &&
                    filters.Any(f => f.Item1 == "name" && f.Item2 == "laptop") &&
                    filters.Any(f => f.Item1 == "basePrice" && f.Item2 == "1000"))), Times.Once);
        }

        [Fact]
        public async Task GetProducts_WithNullFilters_PassesEmptyFilterList()
        {
            // Arrange
            var request = ListItemRequestBuilder.Create()
                .WithFilter(null)
                .Build();

            _mockProductRepository
                .Setup(x => x.GetProducts(
                    It.IsAny<string?>(),
                    It.IsAny<string?>(),
                    It.IsAny<bool>(),
                    It.IsAny<int>(),
                    It.IsAny<int>(),
                    It.IsAny<List<(string, string)>>()))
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
                It.Is<List<(string, string)>>(filters => filters.Count == 0)), Times.Once);
        }

        [Fact]
        public async Task GetProducts_WithFiltersContainingNullValues_HandlesNullsGracefully()
        {
            // Arrange
            var request = ListItemRequestBuilder.Create()
                .WithFilter(new List<FilterItemRequest>
                {
                    new FilterItemRequest { FilterType = null, FilterValue = "laptop" },
                    new FilterItemRequest { FilterType = "basePrice", FilterValue = null },
                    new FilterItemRequest { FilterType = "name", FilterValue = "valid" }
                })
                .Build();

            _mockProductRepository
                .Setup(x => x.GetProducts(
                    It.IsAny<string?>(),
                    It.IsAny<string?>(),
                    It.IsAny<bool>(),
                    It.IsAny<int>(),
                    It.IsAny<int>(),
                    It.IsAny<List<(string, string)>>()))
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
                    filters.Count == 3 &&
                    filters.Any(f => f.Item1 == "" && f.Item2 == "laptop") &&
                    filters.Any(f => f.Item1 == "basePrice" && f.Item2 == "") &&
                    filters.Any(f => f.Item1 == "name" && f.Item2 == "valid"))), Times.Once);
        }

        [Fact]
        public async Task GetProducts_WithSortingParameters_PassesSortingToRepository()
        {
            // Arrange
            var request = ListItemRequestBuilder.Create()
                .WithSortBy("name")
                .WithIsDescending(true)
                .Build();

            _mockProductRepository
                .Setup(x => x.GetProducts(
                    It.IsAny<string?>(),
                    It.IsAny<string?>(),
                    It.IsAny<bool>(),
                    It.IsAny<int>(),
                    It.IsAny<int>(),
                    It.IsAny<List<(string, string)>>()))
                .ReturnsAsync((new List<Product>(), 0));

            _mockMapper
                .Setup(x => x.Map<List<ProductDTO>>(It.IsAny<List<Product>>()))
                .Returns(new List<ProductDTO>());

            // Act
            await _productService.GetProducts(request);

            // Assert
            _mockProductRepository.Verify(x => x.GetProducts(
                request.Keyword,
                "name",
                true,
                request.PageNumber,
                request.PageSize,
                It.IsAny<List<(string, string)>>()), Times.Once);
        }

        [Fact]
        public async Task GetProducts_WhenRepositoryThrowsException_PropagatesException()
        {
            // Arrange
            var request = ListItemRequestBuilder.Create().Build();
            var expectedException = new Exception("Database connection failed");

            _mockProductRepository
                .Setup(x => x.GetProducts(
                    It.IsAny<string?>(),
                    It.IsAny<string?>(),
                    It.IsAny<bool>(),
                    It.IsAny<int>(),
                    It.IsAny<int>(),
                    It.IsAny<List<(string, string)>>()))
                .ThrowsAsync(expectedException);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<Exception>(() => _productService.GetProducts(request));
            exception.Should().Be(expectedException);

            // Verify that the mapper was never called due to the exception
            _mockMapper.Verify(x => x.Map<List<ProductDTO>>(It.IsAny<List<Product>>()), Times.Never);
        }

        [Fact]
        public async Task GetProducts_WhenMapperThrowsException_PropagatesException()
        {
            // Arrange
            var request = ListItemRequestBuilder.Create().Build();
            var mockProducts = new List<Product> { ProductEntityBuilder.Create().Build() };
            var expectedException = new Exception("Mapping failed");

            _mockProductRepository
                .Setup(x => x.GetProducts(
                    It.IsAny<string?>(),
                    It.IsAny<string?>(),
                    It.IsAny<bool>(),
                    It.IsAny<int>(),
                    It.IsAny<int>(),
                    It.IsAny<List<(string, string)>>()))
                .ReturnsAsync((mockProducts, 1));

            _mockMapper
                .Setup(x => x.Map<List<ProductDTO>>(It.IsAny<List<Product>>()))
                .Throws(expectedException);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<Exception>(() => _productService.GetProducts(request));
            exception.Should().Be(expectedException);
        }

        [Theory]
        [InlineData(1, 5)]
        [InlineData(2, 10)]
        [InlineData(3, 20)]
        public async Task GetProducts_WithDifferentPaginationParameters_PassesCorrectValues(int pageNumber, int pageSize)
        {
            // Arrange
            var request = ListItemRequestBuilder.Create()
                .WithPageNumber(pageNumber)
                .WithPageSize(pageSize)
                .Build();

            _mockProductRepository
                .Setup(x => x.GetProducts(
                    It.IsAny<string?>(),
                    It.IsAny<string?>(),
                    It.IsAny<bool>(),
                    It.IsAny<int>(),
                    It.IsAny<int>(),
                    It.IsAny<List<(string, string)>>()))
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
                pageNumber,
                pageSize,
                It.IsAny<List<(string, string)>>()), Times.Once);
        }

        [Fact]
        public async Task GetProducts_LogsInformationCorrectly()
        {
            // Arrange
            var request = ListItemRequestBuilder.Create()
                .WithKeyword("test")
                .WithPageNumber(2)
                .WithPageSize(5)
                .Build();

            var mockProducts = new List<Product> { ProductEntityBuilder.Create().Build() };
            var mappedDtos = new List<ProductDTO> { ProductDTOBuilder.Create().Build() };

            _mockProductRepository
                .Setup(x => x.GetProducts(It.IsAny<string?>(), It.IsAny<string?>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<int>(), It.IsAny<List<(string, string)>>
()))
                .ReturnsAsync((mockProducts, 1));

            _mockMapper
                .Setup(x => x.Map<List<ProductDTO>>(It.IsAny<List<Product>>()))
                .Returns(mappedDtos);

            // Act
            await _productService.GetProducts(request);

            // Assert
            _mockLogger.Verify(
                x => x.Log(
                    LogLevel.Information,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Getting products with keyword: test, Page: 2, Size: 5")),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.Once);

            _mockLogger.Verify(
                x => x.Log(
                    LogLevel.Information,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Retrieved 1 products out of 1 total")),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.Once);
        }

        #endregion

        #region AddProduct Tests

        [Fact]
        public async Task AddProduct_WithValidProduct_ReturnsCreatedProduct()
        {
            // Arrange
            var createProductDto = CreateProductDTOBuilder.Create()
                .WithName("New Product")
                .WithSlug("new-product")
                .WithBasePrice(199.99m)
                .Build();

            var mappedProduct = ProductEntityBuilder.Create()
                .WithName(createProductDto.Name)
                .WithSlug(createProductDto.Slug)
                .WithBasePrice(createProductDto.BasePrice)
                .Build();

            var savedProduct = ProductEntityBuilder.Create()
                .WithId(Guid.NewGuid())
                .WithName(createProductDto.Name)
                .WithSlug(createProductDto.Slug)
                .WithBasePrice(createProductDto.BasePrice)
                .Build();

            var expectedProductDto = ProductDTOBuilder.Create()
                .WithId(savedProduct.Id)
                .WithName(savedProduct.Name)
                .WithSlug(savedProduct.Slug)
                .WithBasePrice(savedProduct.BasePrice)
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

            _mockProductRepository.Verify(x => x.IsSlugUniqueAsync(createProductDto.Slug, null), Times.Once);
            _mockMapper.Verify(x => x.Map<Product>(createProductDto), Times.Once);
            _mockProductRepository.Verify(x => x.AddProduct(mappedProduct), Times.Once);
            _mockMapper.Verify(x => x.Map<ProductDTO>(savedProduct), Times.Once);
        }

        [Fact]
        public async Task AddProduct_WithDuplicateSlug_ThrowsInvalidOperationException()
        {
            // Arrange
            var createProductDto = CreateProductDTOBuilder.Create()
                .WithSlug("duplicate-slug")
                .Build();

            _mockProductRepository
                .Setup(x => x.IsSlugUniqueAsync(createProductDto.Slug, null))
                .ReturnsAsync(false);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<InvalidOperationException>(
                () => _productService.AddProduct(createProductDto));

            exception.Message.Should().Contain("duplicate-slug");
            exception.Message.Should().Contain("already exists");

            _mockProductRepository.Verify(x => x.IsSlugUniqueAsync(createProductDto.Slug, null), Times.Once);
            _mockMapper.Verify(x => x.Map<Product>(It.IsAny<CreateProductDTO>()), Times.Never);
            _mockProductRepository.Verify(x => x.AddProduct(It.IsAny<Product>()), Times.Never);
        }

        [Fact]
        public async Task AddProduct_WhenRepositorySlugCheckThrowsException_PropagatesException()
        {
            // Arrange
            var createProductDto = CreateProductDTOBuilder.Create().Build();
            var expectedException = new Exception("Database error during slug check");

            _mockProductRepository
                .Setup(x => x.IsSlugUniqueAsync(It.IsAny<string>(), It.IsAny<Guid?>()))
                .ThrowsAsync(expectedException);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<Exception>(() => _productService.AddProduct(createProductDto));
            exception.Should().Be(expectedException);
        }

        [Fact]
        public async Task AddProduct_WhenRepositoryAddThrowsException_PropagatesException()
        {
            // Arrange
            var createProductDto = CreateProductDTOBuilder.Create().Build();
            var mappedProduct = ProductEntityBuilder.Create().Build();
            var expectedException = new Exception("Database error during add");

            _mockProductRepository
                .Setup(x => x.IsSlugUniqueAsync(It.IsAny<string>(), It.IsAny<Guid?>()))
                .ReturnsAsync(true);

            _mockMapper
                .Setup(x => x.Map<Product>(It.IsAny<CreateProductDTO>()))
                .Returns(mappedProduct);

            _mockProductRepository
                .Setup(x => x.AddProduct(It.IsAny<Product>()))
                .ThrowsAsync(expectedException);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<Exception>(() => _productService.AddProduct(createProductDto));
            exception.Should().Be(expectedException);
        }

        [Fact]
        public async Task AddProduct_WhenMapperThrowsException_PropagatesException()
        {
            // Arrange
            var createProductDto = CreateProductDTOBuilder.Create().Build();
            var expectedException = new Exception("Mapping error");

            _mockProductRepository
                .Setup(x => x.IsSlugUniqueAsync(It.IsAny<string>(), It.IsAny<Guid?>()))
                .ReturnsAsync(true);

            _mockMapper
                .Setup(x => x.Map<Product>(It.IsAny<CreateProductDTO>()))
                .Throws(expectedException);

            // Act & Assert
            var exception = await Assert.ThrowsAsync<Exception>(() => _productService.AddProduct(createProductDto));
            exception.Should().Be(expectedException);
        }

        [Theory]
        [InlineData("product-1")]
        [InlineData("special-chars-product")]
        [InlineData("very-long-product-slug-name-that-might-cause-issues")]
        public async Task AddProduct_WithDifferentSlugFormats_ValidatesSlugUniqueness(string slug)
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

            _mockMapper
                .Setup(x => x.Map<Product>(It.IsAny<CreateProductDTO>()))
                .Returns(mappedProduct);

            _mockProductRepository
                .Setup(x => x.AddProduct(It.IsAny<Product>()))
                .ReturnsAsync(savedProduct);

            _mockMapper
                .Setup(x => x.Map<ProductDTO>(It.IsAny<Product>()))
                .Returns(ProductDTOBuilder.Create().Build());

            // Act
            await _productService.AddProduct(createProductDto);

            // Assert
            _mockProductRepository.Verify(x => x.IsSlugUniqueAsync(slug, null), Times.Once);
        }

        [Fact]
        public async Task AddProduct_LogsInformationCorrectly()
        {
            // Arrange
            var createProductDto = CreateProductDTOBuilder.Create()
                .WithName("Test Product")
                .WithSlug("test-product")
                .Build();

            var mappedProduct = ProductEntityBuilder.Create().Build();
            var savedProduct = ProductEntityBuilder.Create().WithId(Guid.NewGuid()).WithName("Test Product").Build();

            _mockProductRepository
                .Setup(x => x.IsSlugUniqueAsync(It.IsAny<string>(), It.IsAny<Guid?>()))
                .ReturnsAsync(true);

            _mockMapper
                .Setup(x => x.Map<Product>(It.IsAny<CreateProductDTO>()))
                .Returns(mappedProduct);

            _mockProductRepository
                .Setup(x => x.AddProduct(It.IsAny<Product>()))
                .ReturnsAsync(savedProduct);

            _mockMapper
                .Setup(x => x.Map<ProductDTO>(It.IsAny<Product>()))
                .Returns(ProductDTOBuilder.Create().Build());

            // Act
            await _productService.AddProduct(createProductDto);

            // Assert
            _mockLogger.Verify(
                x => x.Log(
                    LogLevel.Information,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Creating product: Test Product with slug: test-product")),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.Once);

            _mockLogger.Verify(
                x => x.Log(
                    LogLevel.Information,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains($"Successfully created product: {savedProduct.Id} - Test Product")),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.Once);
        }

        [Fact]
        public async Task AddProduct_LogsWarningWhenDuplicateSlug()
        {
            // Arrange
            var createProductDto = CreateProductDTOBuilder.Create()
                .WithSlug("duplicate-slug")
                .Build();

            _mockProductRepository
                .Setup(x => x.IsSlugUniqueAsync(createProductDto.Slug, null))
                .ReturnsAsync(false);

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => _productService.AddProduct(createProductDto));

            _mockLogger.Verify(
                x => x.Log(
                    LogLevel.Warning,
                    It.IsAny<EventId>(),
                    It.Is<It.IsAnyType>((v, t) => v.ToString()!.Contains("Duplicate slug attempted: duplicate-slug")),
                    It.IsAny<Exception>(),
                    It.IsAny<Func<It.IsAnyType, Exception?, string>>()),
                Times.Once);
        }

        #endregion
    }
}
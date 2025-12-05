using ecomBE.Application.DTOs;
using ecomBE.Application.Interfaces;
using ecomBE.WebAPI.Controllers;
using ecomBE.Tests.Builders;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;

namespace ecomBE.Tests.Controllers
{
    public class ProductControllerTests
    {
        private readonly Mock<IProductService> _mockProductService;
        private readonly Mock<ILogger<ProductController>> _mockLogger;
        private readonly ProductController _controller;

        public ProductControllerTests()
        {
            _mockProductService = new Mock<IProductService>();
            _mockLogger = new Mock<ILogger<ProductController>>();
            _controller = new ProductController(_mockProductService.Object, _mockLogger.Object);
        }

        #region GetProducts Tests

        [Fact]
        public async Task GetProducts_ReturnsOkResult_WithProductList()
        {
            // Arrange
            var request = ListItemRequestBuilder.Create()
                .WithPageNumber(1)
                .WithPageSize(10)
                .WithKeyword("test")
                .Build();

            var expectedProducts = new List<ProductDTO>
            {
                ProductDTOBuilder.Create()
                    .WithName("Test Product 1")
                    .WithSlug("test-product-1")
                    .WithBasePrice(99.99m)
                    .Build(),
                ProductDTOBuilder.Create()
                    .WithName("Test Product 2")
                    .WithSlug("test-product-2")
                    .WithBasePrice(149.99m)
                    .Build()
            };

            var expectedResponse = new ListItemResponse<ProductDTO>
            {
                Data = expectedProducts,
                TotalCount = 2
            };

            _mockProductService
                .Setup(x => x.GetProducts(It.IsAny<ListItemRequest>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.GetProducts(request);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = result as OkObjectResult;
            okResult?.Value.Should().BeEquivalentTo(expectedResponse);

            _mockProductService.Verify(x => x.GetProducts(request), Times.Once);
        }

        [Fact]
        public async Task GetProducts_ReturnsNotFound_WhenServiceReturnsNull()
        {
            // Arrange
            var request = ListItemRequestBuilder.Create().Build();

            _mockProductService
                .Setup(x => x.GetProducts(It.IsAny<ListItemRequest>()))
                .ReturnsAsync((ListItemResponse<ProductDTO>?)null);

            // Act
            var result = await _controller.GetProducts(request);

            // Assert
            result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task GetProducts_ReturnsInternalServerError_WhenServiceThrowsException()
        {
            // Arrange
            var request = ListItemRequestBuilder.Create().Build();

            _mockProductService
                .Setup(x => x.GetProducts(It.IsAny<ListItemRequest>()))
                .ThrowsAsync(new Exception("Database connection failed"));

            // Act
            var result = await _controller.GetProducts(request);

            // Assert
            result.Should().BeOfType<ObjectResult>();
            var objectResult = result as ObjectResult;
            objectResult?.StatusCode.Should().Be(500);
        }

        [Fact]
        public async Task GetProducts_WithEmptyResult_ReturnsOkWithEmptyList()
        {
            // Arrange
            var request = ListItemRequestBuilder.Create().Build();
            var expectedResponse = new ListItemResponse<ProductDTO>
            {
                Data = new List<ProductDTO>(),
                TotalCount = 0
            };

            _mockProductService
                .Setup(x => x.GetProducts(It.IsAny<ListItemRequest>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.GetProducts(request);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = result as OkObjectResult;
            var response = okResult?.Value as ListItemResponse<ProductDTO>;
            response?.Data.Should().BeEmpty();
            response?.TotalCount.Should().Be(0);
        }

        [Fact]
        public async Task GetProducts_WithFiltersAndSorting_ReturnsFilteredResults()
        {
            // Arrange
            var request = ListItemRequestBuilder.Create()
                .WithKeyword("electronics")
                .WithSortBy("name")
                .WithIsDescending(true)
                .WithFilter(new List<FilterItemRequest>
                {
                    new FilterItemRequest { FilterType = "name", FilterValue = "laptop" }
                })
                .Build();

            var expectedResponse = new ListItemResponse<ProductDTO>
            {
                Data = new List<ProductDTO>
                {
                    ProductDTOBuilder.Create()
                        .WithName("Gaming Laptop")
                        .WithSlug("gaming-laptop")
                        .Build()
                },
                TotalCount = 1
            };

            _mockProductService
                .Setup(x => x.GetProducts(It.IsAny<ListItemRequest>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.GetProducts(request);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            var okResult = result as OkObjectResult;
            okResult?.Value.Should().BeEquivalentTo(expectedResponse);
        }

        [Theory]
        [InlineData(1, 5)]
        [InlineData(2, 10)]
        [InlineData(3, 20)]
        public async Task GetProducts_WithDifferentPagination_ReturnsCorrectPage(int pageNumber, int pageSize)
        {
            // Arrange
            var request = ListItemRequestBuilder.Create()
                .WithPageNumber(pageNumber)
                .WithPageSize(pageSize)
                .Build();

            var expectedResponse = new ListItemResponse<ProductDTO>
            {
                Data = new List<ProductDTO>(),
                TotalCount = 100
            };

            _mockProductService
                .Setup(x => x.GetProducts(It.IsAny<ListItemRequest>()))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.GetProducts(request);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            _mockProductService.Verify(x => x.GetProducts(It.Is<ListItemRequest>(r => 
                r.PageNumber == pageNumber && r.PageSize == pageSize)), Times.Once);
        }

        #endregion

        #region AddProduct Tests

        [Fact]
        public async Task AddProduct_ReturnsCreatedAtAction_WithValidProduct()
        {
            // Arrange
            var createProductDto = CreateProductDTOBuilder.Create()
                .WithName("New Test Product")
                .WithSlug("new-test-product")
                .WithBasePrice(199.99m)
                .WithCategoryId(Guid.NewGuid())
                .Build();

            var expectedProduct = ProductDTOBuilder.Create()
                .WithName(createProductDto.Name)
                .WithSlug(createProductDto.Slug)
                .WithBasePrice(createProductDto.BasePrice)
                .WithCategoryId(createProductDto.CategoryId)
                .Build();

            _mockProductService
                .Setup(x => x.AddProduct(It.IsAny<CreateProductDTO>()))
                .ReturnsAsync(expectedProduct);

            // Act
            var result = await _controller.AddProduct(createProductDto);

            // Assert
            result.Should().BeOfType<CreatedAtActionResult>();
            var createdResult = result as CreatedAtActionResult;
            createdResult?.Value.Should().BeEquivalentTo(expectedProduct);
            createdResult?.ActionName.Should().Be(nameof(ProductController.GetProducts));

            _mockProductService.Verify(x => x.AddProduct(createProductDto), Times.Once);
        }

        [Fact]
        public async Task AddProduct_ReturnsBadRequest_WhenModelStateIsInvalid()
        {
            // Arrange
            var createProductDto = new CreateProductDTO(); // Invalid - missing required fields
            _controller.ModelState.AddModelError("Name", "Name is required");

            // Act
            var result = await _controller.AddProduct(createProductDto);

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
            _mockProductService.Verify(x => x.AddProduct(It.IsAny<CreateProductDTO>()), Times.Never);
        }

        [Fact]
        public async Task AddProduct_ReturnsBadRequest_WhenServiceThrowsInvalidOperationException()
        {
            // Arrange
            var createProductDto = CreateProductDTOBuilder.Create()
                .WithSlug("duplicate-slug")
                .Build();

            var errorMessage = "A product with this slug already exists";
            _mockProductService
                .Setup(x => x.AddProduct(It.IsAny<CreateProductDTO>()))
                .ThrowsAsync(new InvalidOperationException(errorMessage));

            // Act
            var result = await _controller.AddProduct(createProductDto);

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
            var badRequestResult = result as BadRequestObjectResult;
            var errorResponse = badRequestResult?.Value;
            errorResponse.Should().NotBeNull();
        }

        [Fact]
        public async Task AddProduct_ReturnsInternalServerError_WhenServiceThrowsGenericException()
        {
            // Arrange
            var createProductDto = CreateProductDTOBuilder.Create().Build();

            _mockProductService
                .Setup(x => x.AddProduct(It.IsAny<CreateProductDTO>()))
                .ThrowsAsync(new Exception("Database error"));

            // Act
            var result = await _controller.AddProduct(createProductDto);

            // Assert
            result.Should().BeOfType<ObjectResult>();
            var objectResult = result as ObjectResult;
            objectResult?.StatusCode.Should().Be(500);
        }

        [Fact]
        public async Task AddProduct_WithNullDto_ReturnsBadRequest()
        {
            // Arrange
            CreateProductDTO? createProductDto = null;
            _controller.ModelState.AddModelError("", "Product data is required");

            // Act
            var result = await _controller.AddProduct(createProductDto!);

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
            _mockProductService.Verify(x => x.AddProduct(It.IsAny<CreateProductDTO>()), Times.Never);
        }

        [Theory]
        [InlineData("", "test-slug", 99.99)] // Empty name
        [InlineData("Test Product", "", 99.99)] // Empty slug
        [InlineData("Test Product", "test-slug", -1)] // Negative price
        public async Task AddProduct_WithInvalidData_ReturnsBadRequest(string name, string slug, decimal price)
        {
            // Arrange
            var createProductDto = CreateProductDTOBuilder.Create()
                .WithName(name)
                .WithSlug(slug)
                .WithBasePrice(price)
                .Build();

            // Simulate model validation errors
            if (string.IsNullOrEmpty(name))
                _controller.ModelState.AddModelError(nameof(CreateProductDTO.Name), "Name is required");
            if (string.IsNullOrEmpty(slug))
                _controller.ModelState.AddModelError(nameof(CreateProductDTO.Slug), "Slug is required");
            if (price < 0)
                _controller.ModelState.AddModelError(nameof(CreateProductDTO.BasePrice), "Price must be greater than 0");

            // Act
            var result = await _controller.AddProduct(createProductDto);

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
            _mockProductService.Verify(x => x.AddProduct(It.IsAny<CreateProductDTO>()), Times.Never);
        }

        [Fact]
        public async Task AddProduct_WithComplexProduct_ReturnsCreatedAtAction()
        {
            // Arrange
            var createProductDto = CreateProductDTOBuilder.Create()
                .WithName("Complex Test Product")
                .WithSlug("complex-test-product")
                .WithDescription("A complex product with variants and images")
                .WithBasePrice(299.99m)
                .WithCategoryId(Guid.NewGuid())
                .WithImages(new List<CreateProductImageDTO>
                {
                    new CreateProductImageDTO { Url = "http://example.com/image1.jpg", MimeType = "image/jpeg", SortOrder = 1 }
                })
                .WithVariants(new List<CreateProductVariantDTO>
                {
                    new CreateProductVariantDTO { SKU = "COMP-001", AdditionalPrice = 0m, StockQuantity = 10 }
                })
                .Build();

            var expectedProduct = ProductDTOBuilder.Create()
                .WithName(createProductDto.Name)
                .WithSlug(createProductDto.Slug)
                .WithDescription(createProductDto.Description)
                .WithBasePrice(createProductDto.BasePrice)
                .WithCategoryId(createProductDto.CategoryId)
                .Build();

            _mockProductService
                .Setup(x => x.AddProduct(It.IsAny<CreateProductDTO>()))
                .ReturnsAsync(expectedProduct);

            // Act
            var result = await _controller.AddProduct(createProductDto);

            // Assert
            result.Should().BeOfType<CreatedAtActionResult>();
            var createdResult = result as CreatedAtActionResult;
            createdResult?.Value.Should().BeEquivalentTo(expectedProduct);
        }

        [Fact]
        public async Task AddProduct_WithMinimumRequiredFields_ReturnsCreatedAtAction()
        {
            // Arrange
            var createProductDto = new CreateProductDTO
            {
                Name = "Minimum Product",
                Slug = "minimum-product",
                BasePrice = 1.00m
            };

            var expectedProduct = ProductDTOBuilder.Create()
                .WithName(createProductDto.Name)
                .WithSlug(createProductDto.Slug)
                .WithBasePrice(createProductDto.BasePrice)
                .Build();

            _mockProductService
                .Setup(x => x.AddProduct(It.IsAny<CreateProductDTO>()))
                .ReturnsAsync(expectedProduct);

            // Act
            var result = await _controller.AddProduct(createProductDto);

            // Assert
            result.Should().BeOfType<CreatedAtActionResult>();
            var createdResult = result as CreatedAtActionResult;
            createdResult?.Value.Should().BeEquivalentTo(expectedProduct);
        }

        [Theory]
        [InlineData("USD")]
        [InlineData("EUR")]
        [InlineData("GBP")]
        public async Task AddProduct_WithDifferentCurrencies_ReturnsCreatedAtAction(string currency)
        {
            // Arrange
            var createProductDto = CreateProductDTOBuilder.Create()
                .WithCurrency(currency)
                .Build();

            var expectedProduct = ProductDTOBuilder.Create()
                .WithCurrency(currency)
                .Build();

            _mockProductService
                .Setup(x => x.AddProduct(It.IsAny<CreateProductDTO>()))
                .ReturnsAsync(expectedProduct);

            // Act
            var result = await _controller.AddProduct(createProductDto);

            // Assert
            result.Should().BeOfType<CreatedAtActionResult>();
            var createdResult = result as CreatedAtActionResult;
            var returnedProduct = createdResult?.Value as ProductDTO;
            returnedProduct?.Currency.Should().Be(currency);
        }

        #endregion
    }
}
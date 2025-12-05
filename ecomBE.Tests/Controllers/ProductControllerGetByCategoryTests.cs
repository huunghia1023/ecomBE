using ecomBE.Application.DTOs;
using ecomBE.Application.Interfaces;
using ecomBE.WebAPI.Controllers;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace ecomBE.Tests.Controllers
{
    public class ProductControllerGetByCategoryTests
    {
        private readonly Mock<IProductService> _mockProductService;
        private readonly Mock<ILogger<ProductController>> _mockLogger;
        private readonly ProductController _controller;

        public ProductControllerGetByCategoryTests()
        {
            _mockProductService = new Mock<IProductService>();
            _mockLogger = new Mock<ILogger<ProductController>>();
            _controller = new ProductController(_mockProductService.Object, _mockLogger.Object);
        }

        [Fact]
        public async Task GetProductsByCategory_WithValidCategoryId_ReturnsOkResult()
        {
            // Arrange
            var categoryId = Guid.NewGuid();
            var request = new ListItemRequest
            {
                PageNumber = 1,
                PageSize = 10,
                Keyword = "test"
            };

            var expectedResponse = new ListItemResponse<ProductDTO>
            {
                Data = new List<ProductDTO>
                {
                    new ProductDTO
                    {
                        Id = Guid.NewGuid(),
                        Name = "Test Product",
                        CategoryId = categoryId
                    }
                },
                TotalCount = 1
            };

            _mockProductService
                .Setup(x => x.GetProductsByCategory(categoryId, request))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.GetProductsByCategory(categoryId, request);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            var actualResponse = Assert.IsType<ListItemResponse<ProductDTO>>(okResult.Value);
            Assert.Equal(expectedResponse.Data.Count, actualResponse.Data.Count);
            Assert.Equal(expectedResponse.TotalCount, actualResponse.TotalCount);

            _mockProductService.Verify(x => x.GetProductsByCategory(categoryId, request), Times.Once);
        }

        [Fact]
        public async Task GetProductsByCategory_WithEmptyGuid_ReturnsBadRequest()
        {
            // Arrange
            var categoryId = Guid.Empty;
            var request = new ListItemRequest();

            // Act
            var result = await _controller.GetProductsByCategory(categoryId, request);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            var response = badRequestResult.Value;
            Assert.NotNull(response);

            _mockProductService.Verify(x => x.GetProductsByCategory(It.IsAny<Guid>(), It.IsAny<ListItemRequest>()), Times.Never);
        }

        [Fact]
        public async Task GetProductsByCategory_ServiceReturnsNull_ReturnsNotFound()
        {
            // Arrange
            var categoryId = Guid.NewGuid();
            var request = new ListItemRequest();

            _mockProductService
                .Setup(x => x.GetProductsByCategory(categoryId, request))
                .ReturnsAsync((ListItemResponse<ProductDTO>)null);

            // Act
            var result = await _controller.GetProductsByCategory(categoryId, request);

            // Assert
            var notFoundResult = Assert.IsType<NotFoundObjectResult>(result);
            Assert.NotNull(notFoundResult.Value);

            _mockProductService.Verify(x => x.GetProductsByCategory(categoryId, request), Times.Once);
        }

        [Fact]
        public async Task GetProductsByCategory_ServiceThrowsException_ReturnsInternalServerError()
        {
            // Arrange
            var categoryId = Guid.NewGuid();
            var request = new ListItemRequest();

            _mockProductService
                .Setup(x => x.GetProductsByCategory(categoryId, request))
                .ThrowsAsync(new Exception("Database connection failed"));

            // Act
            var result = await _controller.GetProductsByCategory(categoryId, request);

            // Assert
            var statusResult = Assert.IsType<ObjectResult>(result);
            Assert.Equal(500, statusResult.StatusCode);

            _mockProductService.Verify(x => x.GetProductsByCategory(categoryId, request), Times.Once);
        }

        [Theory]
        [InlineData("")]
        [InlineData("laptop")]
        [InlineData("smartphone")]
        public async Task GetProductsByCategory_WithDifferentKeywords_CallsServiceCorrectly(string keyword)
        {
            // Arrange
            var categoryId = Guid.NewGuid();
            var request = new ListItemRequest { Keyword = keyword };

            var expectedResponse = new ListItemResponse<ProductDTO>
            {
                Data = new List<ProductDTO>(),
                TotalCount = 0
            };

            _mockProductService
                .Setup(x => x.GetProductsByCategory(categoryId, request))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.GetProductsByCategory(categoryId, request);

            // Assert
            Assert.IsType<OkObjectResult>(result);
            _mockProductService.Verify(x => x.GetProductsByCategory(categoryId, request), Times.Once);
        }

        [Theory]
        [InlineData(1, 10)]
        [InlineData(2, 20)]
        [InlineData(5, 50)]
        public async Task GetProductsByCategory_WithDifferentPagination_CallsServiceCorrectly(int pageNumber, int pageSize)
        {
            // Arrange
            var categoryId = Guid.NewGuid();
            var request = new ListItemRequest 
            { 
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            var expectedResponse = new ListItemResponse<ProductDTO>
            {
                Data = new List<ProductDTO>(),
                TotalCount = 0
            };

            _mockProductService
                .Setup(x => x.GetProductsByCategory(categoryId, request))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.GetProductsByCategory(categoryId, request);

            // Assert
            Assert.IsType<OkObjectResult>(result);
            _mockProductService.Verify(x => x.GetProductsByCategory(categoryId, request), Times.Once);
        }

        [Theory]
        [InlineData("name", true)]
        [InlineData("price", false)]
        [InlineData("created", true)]
        public async Task GetProductsByCategory_WithDifferentSorting_CallsServiceCorrectly(string sortBy, bool isDescending)
        {
            // Arrange
            var categoryId = Guid.NewGuid();
            var request = new ListItemRequest 
            { 
                SortBy = sortBy,
                IsDescending = isDescending
            };

            var expectedResponse = new ListItemResponse<ProductDTO>
            {
                Data = new List<ProductDTO>(),
                TotalCount = 0
            };

            _mockProductService
                .Setup(x => x.GetProductsByCategory(categoryId, request))
                .ReturnsAsync(expectedResponse);

            // Act
            var result = await _controller.GetProductsByCategory(categoryId, request);

            // Assert
            Assert.IsType<OkObjectResult>(result);
            _mockProductService.Verify(x => x.GetProductsByCategory(categoryId, request), Times.Once);
        }
    }
}
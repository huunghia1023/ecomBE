using AutoMapper;
using ecomBE.Application.DTOs;
using ecomBE.Application.Services;
using ecomBE.Core.Entities;
using ecomBE.Core.Interfaces;
using Microsoft.Extensions.Logging;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace ecomBE.Tests.Services
{
    public class ProductServiceGetByCategoryTests
    {
        private readonly Mock<IProductRepository> _mockRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly Mock<ILogger<ProductService>> _mockLogger;
        private readonly ProductService _service;

        public ProductServiceGetByCategoryTests()
        {
            _mockRepository = new Mock<IProductRepository>();
            _mockMapper = new Mock<IMapper>();
            _mockLogger = new Mock<ILogger<ProductService>>();
            _service = new ProductService(_mockRepository.Object, _mockMapper.Object, _mockLogger.Object);
        }

        [Fact]
        public async Task GetProductsByCategory_WithValidData_ReturnsCorrectResponse()
        {
            // Arrange
            var categoryId = Guid.NewGuid();
            var request = new ListItemRequest
            {
                PageNumber = 1,
                PageSize = 10,
                Keyword = "test",
                SortBy = "name",
                IsDescending = false
            };

            var products = new List<Product>
            {
                new Product
                {
                    Id = Guid.NewGuid(),
                    Name = "Test Product 1",
                    CategoryId = categoryId
                },
                new Product
                {
                    Id = Guid.NewGuid(),
                    Name = "Test Product 2",
                    CategoryId = categoryId
                }
            };

            var productDtos = new List<ProductDTO>
            {
                new ProductDTO { Id = products[0].Id, Name = "Test Product 1", CategoryId = categoryId },
                new ProductDTO { Id = products[1].Id, Name = "Test Product 2", CategoryId = categoryId }
            };

            _mockRepository
                .Setup(x => x.GetProductsByCategory(categoryId, request.Keyword, request.SortBy, request.IsDescending, request.PageNumber, request.PageSize))
                .ReturnsAsync((products, 2));

            _mockMapper
                .Setup(x => x.Map<List<ProductDTO>>(products))
                .Returns(productDtos);

            // Act
            var result = await _service.GetProductsByCategory(categoryId, request);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Data.Count);
            Assert.Equal(2, result.TotalCount);
            Assert.Equal(productDtos[0].Name, result.Data[0].Name);
            Assert.Equal(productDtos[1].Name, result.Data[1].Name);

            _mockRepository.Verify(x => x.GetProductsByCategory(categoryId, request.Keyword, request.SortBy, request.IsDescending, request.PageNumber, request.PageSize), Times.Once);
            _mockMapper.Verify(x => x.Map<List<ProductDTO>>(products), Times.Once);
        }

        [Fact]
        public async Task GetProductsByCategory_WithNoProducts_ReturnsEmptyResponse()
        {
            // Arrange
            var categoryId = Guid.NewGuid();
            var request = new ListItemRequest();

            var emptyProducts = new List<Product>();
            var emptyProductDtos = new List<ProductDTO>();

            _mockRepository
                .Setup(x => x.GetProductsByCategory(categoryId, It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<int>()))
                .ReturnsAsync((emptyProducts, 0));

            _mockMapper
                .Setup(x => x.Map<List<ProductDTO>>(emptyProducts))
                .Returns(emptyProductDtos);

            // Act
            var result = await _service.GetProductsByCategory(categoryId, request);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result.Data);
            Assert.Equal(0, result.TotalCount);

            _mockRepository.Verify(x => x.GetProductsByCategory(categoryId, It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<int>()), Times.Once);
            _mockMapper.Verify(x => x.Map<List<ProductDTO>>(emptyProducts), Times.Once);
        }

        [Fact]
        public async Task GetProductsByCategory_RepositoryThrowsException_PropagatesException()
        {
            // Arrange
            var categoryId = Guid.NewGuid();
            var request = new ListItemRequest();

            _mockRepository
                .Setup(x => x.GetProductsByCategory(It.IsAny<Guid>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<int>()))
                .ThrowsAsync(new Exception("Database error"));

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() => _service.GetProductsByCategory(categoryId, request));

            _mockRepository.Verify(x => x.GetProductsByCategory(categoryId, It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<int>()), Times.Once);
            _mockMapper.Verify(x => x.Map<List<ProductDTO>>(It.IsAny<List<Product>>()), Times.Never);
        }

        [Theory]
        [InlineData(null)]
        [InlineData("")]
        [InlineData("laptop")]
        [InlineData("smartphone")]
        public async Task GetProductsByCategory_WithDifferentKeywords_PassesCorrectParameters(string keyword)
        {
            // Arrange
            var categoryId = Guid.NewGuid();
            var request = new ListItemRequest { Keyword = keyword };

            var emptyProducts = new List<Product>();
            var emptyProductDtos = new List<ProductDTO>();

            _mockRepository
                .Setup(x => x.GetProductsByCategory(categoryId, keyword, It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<int>()))
                .ReturnsAsync((emptyProducts, 0));

            _mockMapper
                .Setup(x => x.Map<List<ProductDTO>>(emptyProducts))
                .Returns(emptyProductDtos);

            // Act
            await _service.GetProductsByCategory(categoryId, request);

            // Assert
            _mockRepository.Verify(x => x.GetProductsByCategory(categoryId, keyword, It.IsAny<string>(), It.IsAny<bool>(), It.IsAny<int>(), It.IsAny<int>()), Times.Once);
        }

        [Theory]
        [InlineData("name", true)]
        [InlineData("price", false)]
        [InlineData("created", true)]
        [InlineData(null, false)]
        public async Task GetProductsByCategory_WithDifferentSorting_PassesCorrectParameters(string sortBy, bool isDescending)
        {
            // Arrange
            var categoryId = Guid.NewGuid();
            var request = new ListItemRequest 
            { 
                SortBy = sortBy,
                IsDescending = isDescending
            };

            var emptyProducts = new List<Product>();
            var emptyProductDtos = new List<ProductDTO>();

            _mockRepository
                .Setup(x => x.GetProductsByCategory(categoryId, It.IsAny<string>(), sortBy, isDescending, It.IsAny<int>(), It.IsAny<int>()))
                .ReturnsAsync((emptyProducts, 0));

            _mockMapper
                .Setup(x => x.Map<List<ProductDTO>>(emptyProducts))
                .Returns(emptyProductDtos);

            // Act
            await _service.GetProductsByCategory(categoryId, request);

            // Assert
            _mockRepository.Verify(x => x.GetProductsByCategory(categoryId, It.IsAny<string>(), sortBy, isDescending, It.IsAny<int>(), It.IsAny<int>()), Times.Once);
        }

        [Theory]
        [InlineData(1, 10)]
        [InlineData(2, 20)]
        [InlineData(5, 50)]
        public async Task GetProductsByCategory_WithDifferentPagination_PassesCorrectParameters(int pageNumber, int pageSize)
        {
            // Arrange
            var categoryId = Guid.NewGuid();
            var request = new ListItemRequest 
            { 
                PageNumber = pageNumber,
                PageSize = pageSize
            };

            var emptyProducts = new List<Product>();
            var emptyProductDtos = new List<ProductDTO>();

            _mockRepository
                .Setup(x => x.GetProductsByCategory(categoryId, It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), pageNumber, pageSize))
                .ReturnsAsync((emptyProducts, 0));

            _mockMapper
                .Setup(x => x.Map<List<ProductDTO>>(emptyProducts))
                .Returns(emptyProductDtos);

            // Act
            await _service.GetProductsByCategory(categoryId, request);

            // Assert
            _mockRepository.Verify(x => x.GetProductsByCategory(categoryId, It.IsAny<string>(), It.IsAny<string>(), It.IsAny<bool>(), pageNumber, pageSize), Times.Once);
        }
    }
}
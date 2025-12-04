using AutoMapper;
using ecomBE.Application.DTOs;
using ecomBE.Application.Interfaces;
using ecomBE.Core.Interfaces;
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
        public ProductService(IProductRepository productRepository, IMapper mapper)
        {
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task<ListItemResponse<ProductDTO>> GetProducts(ListItemRequest request)
        {
            var filter = request.Filter?.Select(f => (f.FilterType ?? string.Empty, f.FilterValue ?? string.Empty)).ToList() ?? new List<(string, string)>();
            var (products, totalCount) = await _productRepository.GetProducts(request.Keyword, request.SortBy, request.IsDescending, request.PageNumber, request.PageSize, filter);

            var productDtos = _mapper.Map<List<ProductDTO>>(products);
            return new ListItemResponse<ProductDTO>
            {
                Data = productDtos,
                TotalCount = totalCount
            };
        }
    }
}

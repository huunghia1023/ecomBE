using ecomBE.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ecomBE.Core.Interfaces
{
    public interface IProductRepository
    {
        Task<(List<Product> Data, int TotalCount)> GetProducts(string? keyword, string? sortBy, bool isDescending, int pageNumber, int pageSize, List<(string FilterType, string FilterValue)> filters);
    }
}

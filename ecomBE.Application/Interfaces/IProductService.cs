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
        Task<ListItemResponse<ProductDTO>> GetProducts(ListItemRequest request);
    }
}

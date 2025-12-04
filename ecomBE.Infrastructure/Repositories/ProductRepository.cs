using ecomBE.Core.Constants;
using ecomBE.Core.Entities;
using ecomBE.Core.Interfaces;
using ecomBE.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ecomBE.Infrastructure.Repositories
{
    public class ProductRepository: IProductRepository
    {
        private readonly AppDbContext _context;

        public ProductRepository(AppDbContext context)
        {
            _context = context;
        }

        public async Task<(List<Product> Data, int TotalCount)> GetProducts(string? keyword, string? sortBy, bool isDescending, int pageNumber, int pageSize, List<(string FilterType, string FilterValue)> filters)
        {
            var query = _context.Products
                .Include(p => p.Category)
                .Include(p => p.Variants)
                .Include(p => p.Images)
                .AsQueryable();
            //searching
            if (!string.IsNullOrWhiteSpace(keyword))
            {
                query = query.Where(p => p.Name.Contains(keyword) || p.Description.Contains(keyword));
            }

            //Filtering
            if (filters != null && filters.Count > 0)
            {
                foreach (var (filterType, filterValue) in filters)
                {
                    if (string.IsNullOrWhiteSpace(filterValue)) continue;
                    switch (filterType)
                    {
                        case FilterTypeConst.name:
                            query = query.Where(p => p.Name.Contains(filterValue));
                            break;
                        case FilterTypeConst.basePrice:
                            query = query.Where(p => p.BasePrice.ToString() == filterValue);
                            break;
                        default:
                            break;
                    }
                }
            }

            //Sorting
            if(!string.IsNullOrWhiteSpace(sortBy))
            {
                switch (sortBy)
                {
                    case FilterTypeConst.name:
                        query = isDescending? query.OrderByDescending(p => p.Name): query.OrderBy(p => p.Name);
                        break;
                    case FilterTypeConst.basePrice:
                        query = isDescending? query.OrderByDescending(p => p.BasePrice): query.OrderBy(p => p.BasePrice);
                        break;
                    default:
                        break;
                }
            }

            int totalCount = await query.CountAsync();

            //Paging
            List<Product> data = await query.Skip((pageNumber - 1) * pageSize).Take(pageSize).ToListAsync();

            return (data, totalCount);
        }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ecomBE.Application.DTOs
{
    public class ListItemRequest
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? Keyword { get; set; }
        public string? SortBy { get; set; }
        public bool IsDescending { get; set; } = false;
        public List<FilterItemRequest>? Filter { get; set; }
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ecomBE.Application.DTOs
{
    public class ProductImageDTO
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public string Url { get; set; } = default!;
        public string? MimeType { get; set; }
        public int SortOrder { get; set; }

        public ProductDTO Product { get; set; } = default!;
    }
}

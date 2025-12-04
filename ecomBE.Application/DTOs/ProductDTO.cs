using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ecomBE.Application.DTOs
{
    public class ProductDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public string Slug { get; set; } = default!;
        public string? Description { get; set; }
        public decimal BasePrice { get; set; }
        public string Currency { get; set; } = "USD";
        public string Status { get; set; } = "Active";
        public Guid? CategoryId { get; set; }

        public CategoryDTO? Category { get; set; }
        public ICollection<ProductVariantDTO> Variants { get; set; } = new List<ProductVariantDTO>();
        public ICollection<ProductImageDTO> Images { get; set; } = new List<ProductImageDTO>();
    }
}

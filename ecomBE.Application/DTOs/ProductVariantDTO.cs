using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ecomBE.Application.DTOs
{
    public class ProductVariantDTO
    {
        public Guid Id { get; set; }
        public Guid ProductId { get; set; }
        public string SKU { get; set; } = default!;
        public string? AttributesJson { get; set; }
        public decimal? AdditionalPrice { get; set; }
        public int StockQuantity { get; set; }

        public ProductDTO Product { get; set; } = default!;
        public ICollection<InventoryAuditDTO> InventoryAudits { get; set; } = new List<InventoryAuditDTO>();
    }
}

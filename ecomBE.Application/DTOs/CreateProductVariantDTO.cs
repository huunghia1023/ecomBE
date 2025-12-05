using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ecomBE.Application.DTOs
{
    public class CreateProductVariantDTO
    {
        [Required]
        [StringLength(50)]
        public string SKU { get; set; } = default!;
        
        [StringLength(1000)]
        public string? AttributesJson { get; set; }
        
        [Range(0, double.MaxValue, ErrorMessage = "Additional price must be greater than or equal to 0")]
        public decimal? AdditionalPrice { get; set; }
        
        [Range(0, int.MaxValue, ErrorMessage = "Stock quantity must be greater than or equal to 0")]
        public int StockQuantity { get; set; }
    }
}
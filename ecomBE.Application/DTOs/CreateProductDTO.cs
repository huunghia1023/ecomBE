using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ecomBE.Application.DTOs
{
    public class CreateProductDTO
    {
        [Required]
        [StringLength(200)]
        public string Name { get; set; } = default!;
        
        [Required]
        [StringLength(200)]
        public string Slug { get; set; } = default!;
        
        [StringLength(2000)]
        public string? Description { get; set; }
        
        [Required]
        [Range(0, double.MaxValue, ErrorMessage = "Base price must be greater than or equal to 0")]
        public decimal BasePrice { get; set; }
        
        [StringLength(3)]
        public string Currency { get; set; } = "USD";
        
        [StringLength(20)]
        public string Status { get; set; } = "Active";
        
        public Guid? CategoryId { get; set; }
        
        public ICollection<CreateProductImageDTO> Images { get; set; } = new List<CreateProductImageDTO>();
        public ICollection<CreateProductVariantDTO> Variants { get; set; } = new List<CreateProductVariantDTO>();
    }
}
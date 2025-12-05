using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ecomBE.Application.DTOs
{
    public class CreateProductImageDTO
    {
        [Required]
        [Url]
        public string Url { get; set; } = default!;
        
        [StringLength(100)]
        public string? MimeType { get; set; }
        
        public int SortOrder { get; set; }
    }
}
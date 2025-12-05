using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ecomBE.Application.DTOs
{
    public class CreateCategoryDTO
    {
        [Required]
        [StringLength(120)]
        public string Name { get; set; } = default!;
        
        [Required]
        [StringLength(160)]
        public string Slug { get; set; } = default!;
        
        public Guid? ParentCategoryId { get; set; }
        
        public bool IsActive { get; set; } = true;
    }
}
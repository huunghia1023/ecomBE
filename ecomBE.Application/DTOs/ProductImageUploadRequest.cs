using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace ecomBE.Application.DTOs
{
    public class ProductImageUploadRequest
    {
        [Required]
        public Guid ProductId { get; set; }

        [Required]
        public IFormFile Image { get; set; } = default!;

        public int SortOrder { get; set; } = 0;

        public string? Description { get; set; }
    }
}
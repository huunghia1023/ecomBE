using System.ComponentModel.DataAnnotations;

namespace ecomBE.Application.DTOs
{
    public class ProductImageUploadDTO
    {
        [Required]
        public Guid ProductId { get; set; }

        [Required]
        public string FileUrl { get; set; } = default!;

        [StringLength(100)]
        public string? MimeType { get; set; }

        public int SortOrder { get; set; }

        public string? Description { get; set; }
    }
}
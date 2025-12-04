using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ecomBE.Application.DTOs
{
    public class CategoryDTO
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = default!;
        public string Slug { get; set; } = default!;
        public Guid? ParentCategoryId { get; set; }

        public CategoryDTO? ParentCategory { get; set; }
        public ICollection<CategoryDTO> Children { get; set; } = new List<CategoryDTO>();
    }
}

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ecomBE.Application.DTOs
{
    public class FilterItemRequest
    {
        public string? FilterType { get; set; }
        public string? FilterValue { get; set; }
    }
}

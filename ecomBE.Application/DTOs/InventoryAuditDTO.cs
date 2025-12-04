using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ecomBE.Application.DTOs
{
    public class InventoryAuditDTO
    {
        public Guid Id { get; set; }
        public Guid VariantId { get; set; }
        public int Change { get; set; }
        public string Reason { get; set; } = "ManualAdjustment";
        public string? CorrelationId { get; set; }

        public ProductVariantDTO Variant { get; set; } = default!;
    }
}

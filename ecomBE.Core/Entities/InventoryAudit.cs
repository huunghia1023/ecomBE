using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ecomBE.Core.Entities
{
    public class InventoryAudit
    {
        public Guid Id { get; set; }
        public Guid VariantId { get; set; }
        public int Change { get; set; }
        public string Reason { get; set; } = "ManualAdjustment";
        public string? CorrelationId { get; set; }
        public DateTimeOffset CreatedAt { get; set; }

        public ProductVariant Variant { get; set; } = default!;
    }
}

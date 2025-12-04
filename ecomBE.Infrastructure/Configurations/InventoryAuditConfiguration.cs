using ecomBE.Core.Entities;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ecomBE.Infrastructure.Configurations
{
    public class InventoryAuditConfiguration: IEntityTypeConfiguration<InventoryAudit>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<InventoryAudit> builder)
        {
            builder.ToTable("InventoryAudits");
            builder.HasKey(x => x.Id);
            builder.HasOne(x => x.Variant)
             .WithMany(v => v.InventoryAudits)
             .HasForeignKey(x => x.VariantId)
             .OnDelete(DeleteBehavior.Cascade);
            builder.Property(x => x.Change).IsRequired();
            builder.Property(x => x.Reason).HasMaxLength(64).HasDefaultValue("ManualAdjustment");
            builder.Property(x => x.CorrelationId).HasMaxLength(64);
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");

            builder.HasIndex(a => new { a.VariantId, a.CreatedAt });
        }
    }
}

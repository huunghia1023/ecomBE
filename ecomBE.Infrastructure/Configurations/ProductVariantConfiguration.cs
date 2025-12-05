using ecomBE.Core.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ecomBE.Infrastructure.Configurations
{
    public class ProductVariantConfiguration: IEntityTypeConfiguration<ProductVariant>
    {
        /// <summary>
        /// Configures the ProductVariant entity mapping for Entity Framework Core
        /// Sets up relationship with Product, unique SKU constraints, and data types
        /// Defines default values, indexes, and row versioning for variant tracking
        /// </summary>
        public void Configure(EntityTypeBuilder<ProductVariant> builder)
        {
            builder.ToTable("ProductVariants");
            builder.HasKey(pv => pv.Id);
            builder.HasOne(x => x.Product)
             .WithMany(p => p.Variants)
             .HasForeignKey(x => x.ProductId)
             .OnDelete(DeleteBehavior.Cascade);
            builder.Property(x => x.SKU).IsRequired().HasMaxLength(64);
            builder.HasIndex(x => x.SKU).IsUnique();
            builder.Property(x => x.AttributesJson).HasColumnType("nvarchar(max)");
            builder.Property(x => x.AdditionalPrice).HasColumnType("decimal(18,2)");
            builder.Property(x => x.StockQuantity).HasDefaultValue(0);
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
            builder.Property(x => x.UpdatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
            builder.Property(x => x.RowVersion).IsRowVersion();

            builder.HasIndex(pv => pv.ProductId);
            builder.HasIndex(pv => pv.CreatedAt);
        }
    }
}

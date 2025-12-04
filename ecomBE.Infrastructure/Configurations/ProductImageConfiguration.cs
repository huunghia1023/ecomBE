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
    public class ProductImageConfiguration : IEntityTypeConfiguration<ProductImage>
    {
        public void Configure(EntityTypeBuilder<ProductImage> builder)
        {
            builder.ToTable("ProductImages");
            builder.HasKey(x => x.Id);
            builder.HasOne(x => x.Product)
             .WithMany(p => p.Images)
             .HasForeignKey(x => x.ProductId)
             .OnDelete(DeleteBehavior.Cascade);
            builder.Property(x => x.Url).IsRequired().HasMaxLength(512);
            builder.Property(x => x.MimeType).HasMaxLength(128);
            builder.Property(x => x.SortOrder).HasDefaultValue(0);
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");

            builder.HasIndex(x => new { x.ProductId, x.SortOrder });
        }
    }
}

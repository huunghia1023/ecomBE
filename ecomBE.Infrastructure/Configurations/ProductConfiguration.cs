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
    public class ProductConfiguration : IEntityTypeConfiguration<Product>
    {
        /// <summary>
        /// Configures the Product entity mapping for Entity Framework Core
        /// Sets up table structure, constraints, indexes, and default values
        /// Defines relationships with Category, ProductVariant, and ProductImage entities
        /// </summary>
        public void Configure(EntityTypeBuilder<Product> builder)
        {
            builder.ToTable("Products");
            builder.HasKey(p => p.Id);

            builder.Property(x => x.Name).IsRequired().HasMaxLength(160);
            builder.Property(x => x.Slug).IsRequired().HasMaxLength(160);
            builder.HasIndex(x => x.Slug).IsUnique();
            builder.Property(x => x.Description).HasMaxLength(2000);
            builder.Property(x => x.BasePrice).HasColumnType("decimal(18,2)");
            builder.Property(x => x.Currency).IsRequired().HasMaxLength(3);
            builder.Property(x => x.Status).IsRequired().HasMaxLength(40);
            builder.Property(x => x.CreatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
            builder.Property(x => x.UpdatedAt).HasDefaultValueSql("SYSUTCDATETIME()");
            builder.Property(x => x.RowVersion).IsRowVersion();
            builder.HasOne(x => x.Category)
                .WithMany() // No inverse navigation property on Category for Products
                .HasForeignKey(x => x.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);
            builder.HasQueryFilter(x => !x.IsDeleted);

            builder.HasIndex(p => p.CategoryId);
            builder.HasIndex(p => p.CreatedAt);
            builder.HasIndex(p => p.Status);
            builder.HasIndex(p => p.Name);
        }
    }
}

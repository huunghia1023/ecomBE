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
    public class CategoryConfiguration : IEntityTypeConfiguration<Category>
    {
        /// <summary>
        /// Configures the Category entity mapping for Entity Framework Core
        /// Sets up hierarchical self-referencing relationship and table constraints
        /// Defines unique indexes, field lengths, and default values for categories
        /// </summary>
        public void Configure(EntityTypeBuilder<Category> builder)
        {
            builder.ToTable("Categories");
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Name).IsRequired().HasMaxLength(120);
            builder.Property(x => x.Slug).IsRequired().HasMaxLength(160);
            builder.HasIndex(x => x.Slug).IsUnique();
            builder.HasOne(x => x.ParentCategory)
             .WithMany(x => x.Children)
             .HasForeignKey(x => x.ParentCategoryId)
             .OnDelete(DeleteBehavior.Restrict);
            builder.Property(x => x.IsActive).HasDefaultValue(true);
        }
    }
}

using AutoMapper;
using ecomBE.Application.DTOs;
using ecomBE.Core.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ecomBE.Application.Mappings
{
    public class ProductMappingProfile: Profile
    {
        public ProductMappingProfile() 
        {
            CreateMap<Product, ProductDTO>()
                .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category))
                .ForMember(dest => dest.Variants, opt => opt.MapFrom(src => src.Variants))
                .ForMember(dest => dest.Images, opt => opt.MapFrom(src => src.Images));
            CreateMap<ProductDTO, Product>()
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.IsDeleted, opt => opt.Ignore())
                .ForMember(dest => dest.RowVersion, opt => opt.Ignore());

            // Category mappings
            CreateMap<Category, CategoryDTO>()
                .ForMember(dest => dest.ParentCategory, opt => opt.MapFrom(src => src.ParentCategory))
                .ForMember(dest => dest.Children, opt => opt.MapFrom(src => src.Children));

            CreateMap<CategoryDTO, Category>();

            // ProductVariant mappings
            CreateMap<ProductVariant, ProductVariantDTO>()
                .ForMember(dest => dest.Product, opt => opt.Ignore()) // Avoid circular reference
                .ForMember(dest => dest.InventoryAudits, opt => opt.MapFrom(src => src.InventoryAudits));

            CreateMap<ProductVariantDTO, ProductVariant>()
                .ForMember(dest => dest.Product, opt => opt.Ignore());

            // ProductImage mappings
            CreateMap<ProductImage, ProductImageDTO>()
                .ForMember(dest => dest.Product, opt => opt.Ignore()); // Avoid circular reference

            CreateMap<ProductImageDTO, ProductImage>()
                .ForMember(dest => dest.Product, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore());

            // InventoryAudit mappings (if needed)
            CreateMap<InventoryAudit, InventoryAuditDTO>();
            CreateMap<InventoryAuditDTO, InventoryAudit>();
        }
    }
}

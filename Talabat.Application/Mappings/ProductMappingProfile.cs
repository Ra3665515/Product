using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.DTOs.Product;
using Talabat.Core.Entities.Application.Products;

namespace Talabat.Application.Mappings
{
    public class ProductMappingProfile:Profile

    {
        
            public ProductMappingProfile()
            {
                CreateMap<Product, ProductDto>()
                    .ForMember(dest => dest.ProductBrand, opt => opt.MapFrom(src => src.ProductBrand.Name))
                    .ForMember(dest => dest.ProductType, opt => opt.MapFrom(src => src.ProductType.Name))
                    .ForMember(dest => dest.Images, opt => opt.MapFrom(src => src.Images));
            
                CreateMap<Product, UpdateProductDto>()
                    .ForMember(dest => dest.ProductBrand, opt => opt.MapFrom(src => src.ProductBrand.Name))
                    .ForMember(dest => dest.ProductType, opt => opt.MapFrom(src => src.ProductType.Name))
                    .ForMember(dest => dest.Images, opt => opt.MapFrom(src => src.Images));

                CreateMap<Product, ProductDetailsDto>(); 

                CreateMap<ProductBrand, ProductBrandDto>();
                CreateMap<ProductType, ProductTypeDto>();
                CreateMap<ProductImage, ProductImageDto>();
                CreateMap<CreateProductDto, Product>(); 
            }
        }
    }


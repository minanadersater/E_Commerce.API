using AutoMapper;
using E_Commerce.Application.DTO.Products;
using E_Commerce.Application.DTO_s.Products;
using E_Commerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Profiles
{
    public class ProductProfile: Profile
    {
        public ProductProfile()
        {
            CreateMap<Product, BrandDto>();
            CreateMap<ProductType, TypeDto>();

            CreateMap<Product, ProductDto>()

                .ForMember(dist => dist.BrandName, opt => opt.MapFrom(src => src.Brand.Name))
                .ForMember(dist => dist.TypeName, opt => opt.MapFrom(src => src.Brand.Name))
                .ForMember(dist => dist.PictureUrl, opt => opt.MapFrom<PictureUrlResolver>());
        }
    }
}

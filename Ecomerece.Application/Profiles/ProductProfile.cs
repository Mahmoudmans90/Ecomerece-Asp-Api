using AutoMapper;
using Ecomerece.Application.Dto_s.Product;
using Ecomerece.Domain.Entities.Product;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Application.Profiles
{
    public class ProductProfile : Profile
    {
        public ProductProfile()
        {
            CreateMap<Product, ProductDto>().
                ForMember(d => d.BrandName, opt => opt.MapFrom(s => s.Brand.Name)).
                ForMember(d => d.TypeName, opt => opt.MapFrom(s => s.Type.Name)).
                ForMember(d => d.PictureUrl, opt => opt.MapFrom<PictureUrlResolver>());
            CreateMap<ProductsBrand, BrandDto>();
            CreateMap<ProductsType, TypeDto>();
        }
    }
}

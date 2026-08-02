using AutoMapper;
using Ecomerece.Application.Dto_s;
using Ecomerece.Application.Dto_s.Order;
using Ecomerece.Domain.Entities.Order;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Application.Profiles
{
    public class OrderProfile:Profile
    {
        public OrderProfile()
        {
            CreateMap<DliveryMethod , DlivaryMethodDto>().ReverseMap();
            CreateMap<OrderAddress , AddressDto>().ReverseMap();
            CreateMap<Order, OrderToReturnDto>().
                ForMember(dest => dest.DelivaryMethod, opt => opt.MapFrom(src => src.DliveryMethod.ShortName)).
                ForMember(dest => dest.ShippingAdderss, opt => opt.MapFrom(src => src.ShippingAddress)).
                ForMember(dest => dest.Status, opt => opt.MapFrom(src => src.OrderStatus.ToString())).
                ForMember(dest => dest.DelvieryCoast, opt => opt.MapFrom(src => src.DliveryMethod.Cost)).
                ForMember(dest => dest.Total, opt => opt.MapFrom(src => src.GetTotal()));
            CreateMap<OrderItem, OrderItemDto>().
                ForMember(dest => dest.ProductId, opt => opt.MapFrom(src => src.Product.ProductId)).
                ForMember(dest => dest.ProductName, opt => opt.MapFrom(src => src.Product.ProductName)).
                ForMember(dest => dest.Quantity, opt => opt.MapFrom(src => src.Qty)).
                ForMember(dest => dest.PictureUrl, opt => opt.MapFrom<OrderItemPictureUrlResolver>());

        }
    }
}

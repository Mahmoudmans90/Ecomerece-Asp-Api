using AutoMapper;
using Ecomerece.Application.Dto_s.Basket;
using Ecomerece.Domain.Entities.Basket;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Application.Profiles
{
    internal class BasketProfile :Profile
    {
        public BasketProfile()
        {
            CreateMap<CustomerBasketDto, CastomerBasket>().ReverseMap();
            CreateMap<BasketItem , BasketItemDto>().ReverseMap();
        }
    }
}

using AutoMapper;
using AutoMapper.Execution;
using Ecomerece.Application.Dto_s.Order;
using Ecomerece.Domain.Entities.Order;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Application.Profiles
{
    public class OrderItemPictureUrlResolver (IOptions<UrlSettings> options) : IValueResolver<OrderItem , OrderItemDto , string>
    {
        private readonly UrlSettings settings = options.Value;

        public string Resolve(OrderItem source, OrderItemDto destination, string destMember, ResolutionContext context)
        {
            if (string.IsNullOrEmpty(source.Product.PictureUrl))
            {
                return string.Empty;
            }
            return $"{settings.BaseUrl}/Files/{source.Product.PictureUrl}";
        }
    }
}

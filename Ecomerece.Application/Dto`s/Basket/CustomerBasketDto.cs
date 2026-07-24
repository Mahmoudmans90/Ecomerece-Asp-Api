using Ecomerece.Domain.Entities.Basket;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Application.Dto_s.Basket
{
    public class CustomerBasketDto
    {
        public string Id { get; set; } = null!;
        public string? ClientSecret { get; set; }
        public string? PaymentIntentId { get; set; }

        public int? DeliveryMethodId { get; set; }
        public decimal? ShippingPrice { get; set; }
        public ICollection<BasketItem> Items { get; set; } = [];
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Domain.Entities.Basket
{
    public class CastomerBasket
    {
        public string Id { get; set; } = null!;
        public ICollection<BasketItem> Items { get; set; } = [];
        public string? ClientSecret { get; set; }
        public string? PaymentIntentId { get; set; }

        public int? DeliveryMethodId { get; set; } 
        public decimal? ShippingPrice    { get; set; } 
    }
}

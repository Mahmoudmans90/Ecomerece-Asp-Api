using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Domain.Entities.Basket
{
    public class CastomerBasket
    {
        public string Id { get; set; } = null!;
        public ICollection<BasketItem> Items { get; set; } = [];
    }
}

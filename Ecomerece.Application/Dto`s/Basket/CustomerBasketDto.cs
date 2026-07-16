using Ecomerece.Domain.Entities.Basket;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Application.Dto_s.Basket
{
    public class CustomerBasketDto
    {
        public string Id { get; set; } = null!;
        public ICollection<BasketItem> Items { get; set; } = [];
    }
}

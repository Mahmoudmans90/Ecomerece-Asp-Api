using Ecomerece.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Domain.Entities.Order
{
    public class OrderItem : BaseEntitiy<int>
    {
        public ProductItemOrdered Product { get; set; } = default!;
        public decimal Price { get; set; }
        public int Qty { get; set; }
    }
}

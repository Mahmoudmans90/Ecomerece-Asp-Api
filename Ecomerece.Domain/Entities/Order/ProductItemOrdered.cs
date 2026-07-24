using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Domain.Entities.Order
{
    public class ProductItemOrdered
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = default!;
        public string PictureUrl { get; set; } = default!;
    }
}

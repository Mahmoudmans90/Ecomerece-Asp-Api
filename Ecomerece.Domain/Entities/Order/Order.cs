using Ecomerece.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text;

namespace Ecomerece.Domain.Entities.Order
{
    public class Order :BaseEntitiy<Guid>
    {
        public string PayerEmail { get; set; } = default!;
        public DateTime OrderDate { get; set; } = DateTime.Now;
        public ICollection<OrderItem> Items { get; set; } = [];
        public OrderAddress ShippingAddress { get; set; } = default!;
        public string? PaymentIntentId { get; set; }
         
        public DliveryMethod DliveryMethod { get; set; } = default!;
        [ForeignKey("DliveryMethod")]
        public int DliveryMethodId { get; set; }
        public OrderStatus OrderStatus { get; set; } = OrderStatus.Pending;
        public decimal Suptotal {  get; set; }
        public decimal GetTotal() => DliveryMethod.Coast > 0 ? Suptotal + DliveryMethod.Coast : Suptotal;
    }
}

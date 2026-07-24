using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Application.Dto_s.Order
{
    public class OrderToReturnDto
    {
        public Guid Id { get; set; }
        
        public string PayerEmail { get; set; } = default!;
        public DateTime OrderDate { get; set; }
        public ICollection<OrderItemDto> Items { get; set; } = [];
        public AddressDto ShippingAdderss { get; set; } = default!;
        public string DelivaryMethod { get; set; } = default!;
        public string Status { get; set; } = default!;
        public decimal SupTotal { get; set; }
        public decimal Total { get; set; }
        public decimal DelvieryCoast { get; set; }
     }
}

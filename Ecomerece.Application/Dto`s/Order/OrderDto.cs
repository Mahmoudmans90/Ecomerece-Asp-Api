using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace Ecomerece.Application.Dto_s.Order
{
    public class OrderDto
    {
        [Required]
        public string BasketId { get; set; } = default!;
        [Required]
        public int DeliveryMethod { get; set; } 
        [Required]
        public AddressDto ShippingAddress { get; set; } = default!;
    }
}

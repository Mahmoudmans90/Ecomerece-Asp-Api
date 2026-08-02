using Ecomerece.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Ecomerece.Domain.Entities.Order
{
    public class DliveryMethod :BaseEntitiy<int>
    {
        public string ShortName { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string DeliveryTime { get; set; } = default!;
        [JsonPropertyName("Price")]

        public decimal Cost { get; set; } = default!;
    }
}

using Ecomerece.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Domain.Entities.Order
{
    public class DliveryMethod :BaseEntitiy<int>
    {
        public string ShortName { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string DlivaryTime { get; set; } = default!;
        public decimal Coast { get; set; } = default!;
    }
}

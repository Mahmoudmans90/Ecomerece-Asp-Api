using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Application.Dto_s.Order
{
    public class DlivaryMethodDto
    {
        public int Id { get; set; }

        public string ShortName { get; set; } = default!;
        public string Description { get; set; } = default!;
        public string DlivaryTime { get; set; } = default!;
        public decimal Coast { get; set; } = default!;
    }
}

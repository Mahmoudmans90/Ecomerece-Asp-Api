using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Domain.Common
{
    public class BaseEntitiy<Tkey>
    {
        public Tkey Id { get; set; } = default!;
    }
}

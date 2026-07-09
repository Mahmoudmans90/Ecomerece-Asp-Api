using Ecomerece.Domain.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Domain.Entities.Product
{
    public class ProductsType : BaseEntitiy<int>
    {
        public string Name { get; set; } = null!;
    }
}

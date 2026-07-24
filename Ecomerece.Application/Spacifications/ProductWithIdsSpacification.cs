using Ecomerece.Domain.Entities.Product;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Application.Spacifications
{
    public class ProductWithIdsSpacification : BaseSpacification<Product , int>
    {
        public ProductWithIdsSpacification(IEnumerable<int> ids):base(p=>ids.Contains(p.Id))
        {
            
        }
    }
}

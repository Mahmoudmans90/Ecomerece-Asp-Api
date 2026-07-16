using Ecomerece.Application.Params;
using Ecomerece.Domain.Entities.Product;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Application.Spacifications
{
    public class ProductCountSpacification :BaseSpacification<Product , int>
    {
        public ProductCountSpacification(ProductQueryParams queryParams) : base(
            b =>
            (!queryParams.BrandId.HasValue || b.BrandId == queryParams.BrandId) &&
            (!queryParams.TypeId.HasValue || b.TypeId == queryParams.TypeId) &&
            (string.IsNullOrEmpty(queryParams.searchValue) || b.Name.ToLower().Contains(queryParams.searchValue.ToLower()))

            )
        {
            
        }
    }
}

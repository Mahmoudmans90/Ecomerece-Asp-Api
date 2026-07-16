using Ecomerece.Application.Params;
using Ecomerece.Domain.Entities.Product;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Application.Spacifications
{
    public class ProductSpacification: BaseSpacification<Product , int>
    {
        public ProductSpacification(ProductQueryParams queryParams) :base(
            b=>
            (!queryParams.BrandId.HasValue || b.BrandId == queryParams.BrandId) &&
            (!queryParams.TypeId.HasValue || b.TypeId == queryParams.TypeId) &&
            (string.IsNullOrEmpty(queryParams.searchValue) || b.Name.ToLower().Contains(queryParams.searchValue.ToLower()))
            
            )
        {
            AddInclude(p => p.Brand);
            AddInclude(p => p.Type);
            switch (queryParams.sort)
            {
                case ProductSortingOptions.NameAsc: AddOrderBy(p => p.Name); break;
                case ProductSortingOptions.NameDesc: AddOrderByDesc(p => p.Name); break;
                case ProductSortingOptions.PriceAsc: AddOrderBy(p => p.Price); break;
                case ProductSortingOptions.PriceDesc: AddOrderByDesc(p => p.Price); break;
                _:AddOrderBy(p=>p.Name); break; 
            }
            ApplayPagination(queryParams.PageSize, queryParams.PageIndex);
        }
        public ProductSpacification(int id) : base(b=>b.Id == id)
        {
            AddInclude(p => p.Brand);
            AddInclude(p => p.Type);
        }
    
    }
}

using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Application.Params
{
    public class ProductQueryParams
    {
        public int? BrandId { get; set; }
        public int? TypeId { get; set; }
        public string? searchValue { get; set; }
        public ProductSortingOptions sort {  get; set; }
        public int PageIndex { get; set; } = 1;
        private const int DefultPageCount = 5;
        private const int MaxPageCount = 10;
        public int pageSize = DefultPageCount;
        public int PageSize
        {
            get => pageSize;
            set => pageSize = value > MaxPageCount ? MaxPageCount : (value < 1 ? DefultPageCount : value)   ;
        }
    }
}

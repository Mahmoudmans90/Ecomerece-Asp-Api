using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Application.Common
{
    public class PagonatedResult<TEntity>
    {
        public PagonatedResult(IReadOnlyList<TEntity> data, int pageIndex, int pageSize, int totalCount)
        {
            Data = data;
            PageIndex = pageIndex;
            PageSize = pageSize;
            TotalCount = totalCount;
        }

        public IReadOnlyList<TEntity> Data { get; set; } = [];
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }

    }
}

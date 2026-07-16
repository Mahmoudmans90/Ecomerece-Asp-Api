using Ecomerece.Application.Common;
using Ecomerece.Application.Dto_s.Product;
using Ecomerece.Application.Params;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Application.Contructs
{
    public interface IProductService
    {
        Task<Result<PagonatedResult<ProductDto>>> GetAllProductAsync(ProductQueryParams queryParams, CancellationToken ct=default);
        Task<Result<IReadOnlyList<BrandDto>>> GetAllBrandsAsync(CancellationToken ct=default);
        Task<Result<IReadOnlyList<TypeDto>>> GetAllTypeAsync(CancellationToken ct=default);
        Task<Result<ProductDto>> GetProductByIdAsync(int id, CancellationToken ct = default);
    }
}

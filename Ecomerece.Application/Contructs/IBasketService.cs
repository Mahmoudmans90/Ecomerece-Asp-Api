using Ecomerece.Application.Common;
using Ecomerece.Application.Dto_s.Basket;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Application.Contructs
{
    public interface IBasketService
    {
        Task<Result<CustomerBasketDto>> GetBasketAsync(string id, CancellationToken ct = default);
        Task<Result<CustomerBasketDto>> CreateOrUpdateBasketAsync(CustomerBasketDto basket, CancellationToken ct = default);
        Task<Result<bool>> DeleteBasketAsync(string id, CancellationToken ct = default);
    }
}

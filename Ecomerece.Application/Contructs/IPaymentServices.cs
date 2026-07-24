using Ecomerece.Application.Common;
using Ecomerece.Application.Dto_s.Basket;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Application.Contructs
{
    public interface IPaymentServices
    {
        Task<Result<CustomerBasketDto>> CreateOrUpdatePaymentIntentAsync(string BasketId, CancellationToken ct = default);
     }
}

using Ecomerece.Domain.Entities.Basket;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Domain.Contracts
{
    public interface IBasketRepository
    {
        Task<CastomerBasket?> GetBasketAsync(string basketId , CancellationToken ct =default);
        Task<CastomerBasket?> CreateOrUpdateBasket(CastomerBasket basket ,TimeSpan? timeToLive = null, CancellationToken ct =default);
        Task<bool> DeleteBasket(string basketId, CancellationToken ct);
    }
}

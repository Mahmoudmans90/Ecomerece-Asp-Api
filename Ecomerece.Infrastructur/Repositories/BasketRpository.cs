using Ecomerece.Domain.Contracts;
using Ecomerece.Domain.Entities.Basket;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Ecomerece.Infrastructur.Repositories
{
    public class BasketRpository : IBasketRepository
    {
        private readonly IDatabase database;
        public BasketRpository(IConnectionMultiplexer connection)
        {
            database = connection.GetDatabase();
        }
        public async Task<CastomerBasket?> CreateOrUpdateBasket(CastomerBasket basket, TimeSpan? timeToLive = null, CancellationToken ct = default)
        {
            var json = JsonSerializer.Serialize(basket);
            var success = await database.StringSetAsync(basket.Id , json , timeToLive ?? TimeSpan.FromDays(30));
            return success ? basket : null;
        }

        public async Task<bool> DeleteBasket(string basketId, CancellationToken ct)
        {
            return await database.KeyDeleteAsync(basketId);
        }

        public async Task<CastomerBasket?> GetBasketAsync(string basketId, CancellationToken ct = default)
        {
            var basket = await database.StringGetAsync(basketId);
            if (basket.IsNullOrEmpty)
            {
                return null;
            }
            return JsonSerializer.Deserialize<CastomerBasket>(basket.ToString());
        }
    }
}

using Ecomerece.Domain.Contracts;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Infrastructur.Repositories
{
    public class CachRepository : ICachRepository
    {
        private readonly IDatabase database;

        public CachRepository(IConnectionMultiplexer connection)
        {
            this.database = connection.GetDatabase();
        }
        public async Task<string?> GetAsync(string CashKey, CancellationToken ct = default)
        {
            var res = await database.StringGetAsync(CashKey);
            return res.IsNullOrEmpty ? null : res.ToString(); 
        }

        public async Task SetAsync(string CashKey, string CashValue, TimeSpan timeTolive, CancellationToken ct = default)
        {
            await database.StringSetAsync(CashKey,CashValue , timeTolive);
        }
    }
}

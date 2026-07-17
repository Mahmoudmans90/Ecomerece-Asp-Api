using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Domain.Contracts
{
    public interface ICachRepository
    {
        public Task<string?> GetAsync(string CashKey, CancellationToken ct = default);
        public Task SetAsync(string CashKey ,string CashValue , TimeSpan timeTolive, CancellationToken ct = default);
    }
}

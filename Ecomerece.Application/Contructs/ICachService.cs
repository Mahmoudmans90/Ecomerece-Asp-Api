using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Application.Contructs
{
    public interface ICachService
    {
        Task<string?> GetAsync(string CachKey , CancellationToken ct =default);
        Task SetAsync(string  CachKey , object CachValue, TimeSpan timeToLive ,CancellationToken ct = default);
    }
}

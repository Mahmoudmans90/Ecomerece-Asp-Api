using Ecomerece.Application.Contructs;
using Ecomerece.Domain.Contracts;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Ecomerece.Application.Services
{
    public class CachServices : ICachService
    {
        private readonly ICachRepository cachRepository;

        public CachServices(ICachRepository cachRepository)
        {
            this.cachRepository = cachRepository;
        }
        public async Task<string?> GetAsync(string CachKey, CancellationToken ct = default)
        {
            return await cachRepository.GetAsync(CachKey, ct);
        }

        public async Task SetAsync(string CachKey, object CachValue,  TimeSpan timeTolive,CancellationToken ct = default)
        {
            var json = JsonSerializer.Serialize(CachValue , new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            });
             await cachRepository.SetAsync(CachKey, json , timeTolive,ct);


        }
    }
}

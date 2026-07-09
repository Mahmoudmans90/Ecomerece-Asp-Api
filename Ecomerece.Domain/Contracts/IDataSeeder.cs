using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Domain.Contracts
{
    public interface IDataSeeder
    {
        Task SeedAsync(CancellationToken ct);
    }
}

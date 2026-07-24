using Ecomerece.Domain.Contracts;
using Ecomerece.Domain.Entities.Order;
using Ecomerece.Domain.Entities.Product;
using Ecomerece.Infrastructur.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json;

namespace Ecomerece.Infrastructur.Seeding
{
    public class CatalogDataSeeder(StoreDbContext context , ILogger<CatalogDataSeeder> logger) : IDataSeeder
    {
        public async Task SeedAsync(CancellationToken ct = default)
        {
            try
            {
                var pending = await context.Database.GetPendingMigrationsAsync();
                if (pending.Count() > 0)
                {
                    await context.Database.MigrateAsync();

                }
                var seedPath = Path.Combine(AppContext.BaseDirectory, "DataSeed");
                await seedIfEmptyAsync<ProductsBrand>(seedPath, "brands.json", ct);
                await seedIfEmptyAsync<ProductsType>(seedPath, "types.json", ct);
                await seedIfEmptyAsync<Product>(seedPath, "products.json", ct);
                await seedIfEmptyAsync<DliveryMethod>(seedPath, "delivery.json", ct);
            }
            catch (Exception)
            {
                logger.LogError("Fail To load date");
                throw;
            }
        }
        private async Task seedIfEmptyAsync<T>(string root, string fileName, CancellationToken ct) where T : class{

            if (await context.Set<T>().AnyAsync(ct)) return;
            var filePath = Path.Combine(root, fileName);
            if (!File.Exists(filePath))
            {
                logger.LogWarning($"Seed Fali as the file not found {fileName}");
                return;
            }
            await using var stream = File.OpenRead(filePath);
            var items = await JsonSerializer.DeserializeAsync<List<T>>(stream , new JsonSerializerOptions { PropertyNameCaseInsensitive = true} , ct);

            if(items?.Count > 0) await context.Set<T>().AddRangeAsync(items);
            await context.SaveChangesAsync(ct);

        }
    }
}

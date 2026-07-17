using Ecomerece.Domain.Contracts;
using Ecomerece.Infrastructur.Data;
using Ecomerece.Infrastructur.Seeding;
using Microsoft.EntityFrameworkCore;

namespace Ecomerece.Api.Extentions
{
    public static class ProgramExtentions
    {
        public static async Task MigrateAndSeedAsync(this WebApplication app)
        {
            var scope = app.Services.CreateScope();
            var seeder = scope.ServiceProvider.GetRequiredKeyedService<IDataSeeder>("Catalog");
            await seeder.SeedAsync(CancellationToken.None); 


            var seederId = scope.ServiceProvider.GetRequiredKeyedService<IDataSeeder>("Identity");
            await seederId.SeedAsync(CancellationToken.None);
        }
    }
}

using Ecomerece.Domain.Contracts;
using Ecomerece.Infrastructur.Data;
using Ecomerece.Infrastructur.Repositories;
using Ecomerece.Infrastructur.Seeding;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Infrastructur
{
    public static class InfraStructureServicesRegistrations
    {
        public static IServiceCollection AddInfraStructureServices(this IServiceCollection services , IConfiguration configuration)
        {
            services.AddDbContext<StoreDbContext>(options =>
            {
                options.UseSqlServer(configuration  .GetConnectionString("StoreDbContext") ,

                 sqlOptions => sqlOptions.EnableRetryOnFailure());
            });
            services.AddKeyedScoped<IDataSeeder, CatalogDataSeeder>("Catalog");
            services.AddScoped<IUnitOfWork , UnitOfWork>();
            services.AddSingleton<IConnectionMultiplexer>(opt =>
            {
                return ConnectionMultiplexer.Connect(configuration.GetConnectionString("RedisConnection"));
            });
            services.AddScoped<IBasketRepository, BasketRpository>();
            return services;
        }
    }
}

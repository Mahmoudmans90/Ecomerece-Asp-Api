using Ecomerece.Domain.Entities.Order;
using Ecomerece.Domain.Entities.Product;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Infrastructur.Data
{
    public class StoreDbContext :DbContext
    {

        public StoreDbContext(DbContextOptions<StoreDbContext> options):base(options) 
        {
            
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(StoreDbContext).Assembly);
        }

        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems{ get; set; }
        public DbSet<DliveryMethod> DliveryMethods { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<ProductsBrand> Brands { get; set; }
        public DbSet<ProductsType> Types { get; set; }
    }
}

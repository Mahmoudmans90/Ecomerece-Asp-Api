using Ecomerece.Domain.Entities.Order;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Infrastructur.Data.Configurations
{
    public class OrderConfigurations : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.Property(o => o.Suptotal).HasColumnType("decimal(10,2)");
            builder.Property(o=>o.PayerEmail).IsRequired().HasMaxLength(250);
            builder.Property(o=>o.OrderStatus).HasConversion<string>().HasMaxLength(250);
            builder.OwnsOne(o => o.ShippingAddress);
        }
    }
}

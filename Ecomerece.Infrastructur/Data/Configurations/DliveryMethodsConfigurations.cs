using Ecomerece.Domain.Entities.Order;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace Ecomerece.Infrastructur.Data.Configurations
{
    public class DliveryMethodsConfigurations : IEntityTypeConfiguration<DliveryMethod>
    {
        public void Configure(Microsoft.EntityFrameworkCore.Metadata.Builders.EntityTypeBuilder<DliveryMethod> builder)
        {
            builder.Property(d => d.Coast).HasColumnType("decimal(10,2)");
            builder.Property(d => d.ShortName).HasColumnType("varchar").HasMaxLength(50);
            builder.Property(d => d.Description ).HasColumnType("varchar").HasMaxLength(100);
            builder.Property(d => d.DlivaryTime).HasColumnType("varchar").HasMaxLength(50);
        }
    }
}

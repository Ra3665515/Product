using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entities.Application.Orders;

namespace Talabat.Infrastructure.Configuration.Orders
{
    public class OrderConfig : IEntityTypeConfiguration<Order>
    {
        public void Configure(EntityTypeBuilder<Order> builder)
        {
            builder.HasKey(x => x.Id);
            builder.Property(x => x.Id).UseIdentityColumn();
            builder.Property(x => x.SubTotal).HasColumnType("decimal(18,2)");

            builder.Property(x => x.Status).HasConversion(
                x => x.ToString(),
                x => (OrderStatus)Enum.Parse(typeof(OrderStatus), x));
            builder.HasOne(x => x.PaymentMethod)
          .WithMany(x => x.Orders)
          .HasForeignKey(x => x.PaymentMethodId)
          .OnDelete(DeleteBehavior.Restrict);

            builder.OwnsOne(x => x.ShippingAddress, x => x.WithOwner());

            builder.HasOne(x => x.DeliveryMethod).WithMany(x => x.Orders).HasForeignKey(x => x.DeliveryMethodId).OnDelete(DeleteBehavior.SetNull);
        }
    }
}

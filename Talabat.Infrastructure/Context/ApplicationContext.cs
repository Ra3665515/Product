using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entities.Application.Orders;
using Talabat.Core.Entities.Application.Products;
using Talabat.Infrastructure.Configuration.Orders;
using Talabat.Infrastructure.Configuration.Products;

namespace Talabat.Infrastructure.Context
{
    public class ApplicationContext : DbContext
    {
        public ApplicationContext(DbContextOptions<ApplicationContext> option) : base(option)
        {

        }

        public DbSet<Product> Products { get; set; }
        public DbSet<ProductType> ProductTypes { get; set; }
        public DbSet<ProductImage> ProductImages { get; set; }

        public DbSet<ProductBrand> ProductBrands { get; set; }
        public DbSet<Order> Orders { get; set; }
        public DbSet<OrderItem> OrderItems { get; set; }
        public DbSet<DeliveryMethod> DeliveryMethods { get; set; }
        public DbSet<PaymentMethod> paymentMethods { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            #region Old Configurations
            //builder.ApplyConfiguration(new ProductConfig());
            //builder.ApplyConfiguration(new ProductBrandConfig());
            //builder.ApplyConfiguration(new ProductTypeConfig());
            //builder.ApplyConfiguration(new OrderConfig());
            //builder.ApplyConfiguration(new OrderItemConfig());
            //builder.ApplyConfiguration(new DeliveryMethodConfig());
            #endregion

            builder.ApplyConfigurationsFromAssembly(Assembly.GetExecutingAssembly());

            base.OnModelCreating(builder);
        }
    }

}

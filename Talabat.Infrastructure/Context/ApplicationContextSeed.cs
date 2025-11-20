using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using Talabat.Core.Entities.Application.Orders;
using Talabat.Core.Entities.Application.Products;

namespace Talabat.Infrastructure.Context
{
    public static class ApplicationContextSeed
    {
        public static async Task SeedAsync(ApplicationContext context)
        {
            //C:\Users\Options\source\repos\Presentation\Talabat.Api\Talabat.Infrastructure\Repository\DataSeed\
            var relativePath = "../Talabat.Infrastructure/Repository/DataSeed/";
            var path = Path.GetFullPath(relativePath);

            if (!context.Set<ProductBrand>().Any())
            {
                var brandsData = File.ReadAllText(path + "Products/brands.json");
                var brands = JsonSerializer.Deserialize<List<ProductBrand>>(brandsData);
                if (brands?.Count > 0)
                    await context.Set<ProductBrand>().AddRangeAsync(brands);
            }

            if (!context.Set<ProductType>().Any())
            {
                var typesData = File.ReadAllText(path + "Products/types.json");
                var types = JsonSerializer.Deserialize<List<ProductType>>(typesData);
                if (types?.Count > 0)
                    await context.Set<ProductType>().AddRangeAsync(types);
            }

            if (!context.Set<Product>().Any())
            {
                var productsData = File.ReadAllText(path + "Products/products.json");
                var products = JsonSerializer.Deserialize<List<Product>>(productsData);
                if (products?.Count > 0)
                    await context.Set<Product>().AddRangeAsync(products);
            }

            if (!context.Set<DeliveryMethod>().Any())
            {
                var deliveryMethodsData = File.ReadAllText(path + "Orders/delivery.json");
                var deliveryMethods = JsonSerializer.Deserialize<List<DeliveryMethod>>(deliveryMethodsData);
                if (deliveryMethods?.Count > 0)
                    await context.Set<DeliveryMethod>().AddRangeAsync(deliveryMethods);
            }
            if (!context.Set<PaymentMethod>().Any())
            {
                var paymentMethods = new List<PaymentMethod>
                {
                    new PaymentMethod
                    {
                        Name = "CreditCard",
                        Description = "Credit Card Payments (Visa, MasterCard, Amex)",
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    },
                    new PaymentMethod
                    {
                        Name = "PayPal",
                        Description = "PayPal Digital Wallet",
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    },
                    new PaymentMethod
                    {
                        Name = "VodafoneCash",
                        Description = "Vodafone Cash Mobile Payments",
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    },
                    new PaymentMethod
                    {
                        Name = "BankTransfer",
                        Description = "Bank Transfer Payments",
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow
                    }
                };

                await context.Set<PaymentMethod>().AddRangeAsync(paymentMethods);
            }
            await context.SaveChangesAsync();

                if (!context.Set<ProductBrand>().Any() ||
                    !context.Set<ProductType>().Any() ||
                    !context.Set<Product>().Any() ||
                    !context.Set<DeliveryMethod>().Any())
                    await context.SaveChangesAsync();
            }
        }

    } 

using Microsoft.EntityFrameworkCore;
using StackExchange.Redis;
using Talabat.Api.Image;
using Talabat.Application.Interfaces;
using Talabat.Application.Notifications.Implementations;
using Talabat.Application.Notifications.Interfaces;
using Talabat.Application.Notifications.Observers;
using Talabat.Application.Payments;
using Talabat.Application.Services;
using Talabat.Application.Startegies;
using Talabat.Core.Interfaces;
using Talabat.Infrastructure.Context;
using Talabat.Infrastructure.Repository;
using Talabat.Infrastructure.Repository.Data;

namespace Talabat.Api.Extensions
{
    public static class DataServicesExtensions
    {
        public static IServiceCollection AddDataServices(this IServiceCollection services, IConfiguration configuration)
        {
            #region Entity Framework Contexts
            services.AddDbContext<ApplicationContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("ApplicationConnection")));

            services.AddDbContext<IdentityContext>(options =>
                options.UseSqlServer(configuration.GetConnectionString("IdentityConnection")));
            #endregion
            #region Redis
            services.AddSingleton<IConnectionMultiplexer>(provider =>
            {
                var connectionString = configuration.GetConnectionString("Redis");
                var config = ConfigurationOptions.Parse(connectionString);
                return ConnectionMultiplexer.Connect(config);
            });
            #endregion
            #region Repositories
            services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));
            services.AddScoped<IBasketRepository, BasketRepository>();
            services.AddScoped<IRedisUnitOfWork, RedisUnitOfWork>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();
            services.AddScoped<ICurrentUserService, CurrentUserService>();
            services.AddScoped<ITokenService, TokenService>();
            services.AddScoped<IImageUploadService, ImageUploadService>();
            // Notifications
            services.AddScoped<IProductNotifier, ProductNotifier>();
            services.AddScoped<IProductObserver, EmailNotificationObserver>();

            // Services
            services.AddScoped<IEmailService, EmailService>();

            // Product Service
            services.AddScoped<IProductService, ProductService>();
            #endregion
            #region Payment
            services.AddScoped<IPaymentStrategy, CreditCardPaymentStrategy>();
            services.AddScoped<IPaymentStrategy, PayPalPaymentStrategy>();
            services.AddScoped<IPaymentStrategy, VodafoneCashPaymentStrategy>();
            services.AddScoped<IPaymentStrategy, BankTransferPaymentStrategy>();
            services.AddScoped<IPaymentMethodService, PaymentMethodService>();

            services.AddScoped<IPaymentStrategyFactory, PaymentStrategyFactory>();
            services.AddScoped<IPaymentService, PaymentService>();
            #endregion

            return services;
        }
    }
}
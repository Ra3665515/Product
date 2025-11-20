using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;
using Talabat.Api.Errors;
using Talabat.Application.Interfaces;
using Talabat.Application.Mappings;
using Talabat.Application.Mappings.Identity;
using Talabat.Application.Mappings.Redis;
using Talabat.Application.MediatorDesignPattern.Commands.OrderCommands;
using Talabat.Application.MediatorDesignPattern.Commands.ProductCommands;
using Talabat.Application.MediatorDesignPattern.Commands.Redis;
using Talabat.Application.MediatorDesignPattern.Handlers.OrderHandlers;
using Talabat.Application.MediatorDesignPattern.Queries.OrderQueries;
using Talabat.Application.MediatorDesignPattern.Queries.OrderQueries;
using Talabat.Application.MediatorDesignPattern.Queries.OrderQueries;
using Talabat.Application.MediatorDesignPattern.Queries.ProductQueries;
using Talabat.Application.MediatorDesignPattern.Queries.RedisQueries;
using Talabat.Application.Services;

namespace Talabat.Api.Extensions
{
    public static class ApplicationServicesExtensions
    {
        public static IServiceCollection AddApplicationServices(this IServiceCollection services, IConfiguration configuration)
        {
            #region AutoMapper
            services.AddAutoMapper(cfg =>
            {
                cfg.AddProfile<OrderMappingProfile>();
                cfg.AddProfile<ProductMappingProfile>();
                cfg.AddProfile<IdentityMappingProfile>();
                cfg.AddProfile<BasketProfile>();
                cfg.AddProfile<PaymentMappingProfile>();


            });
            #endregion

            #region MediatR
            services.AddMediatR(cfg =>
            {
                cfg.RegisterServicesFromAssembly(typeof(Program).Assembly); // API
                cfg.RegisterServicesFromAssembly(typeof(GetAllOrdersQuery).Assembly);
                cfg.RegisterServicesFromAssembly(typeof(GetBasketQuery).Assembly); // Redis 
                cfg.RegisterServicesFromAssembly(typeof(CreateOrderCommand).Assembly);
                cfg.RegisterServicesFromAssembly(typeof(GetOrdersForUserQuery).Assembly);
                cfg.RegisterServicesFromAssembly(typeof(CreateBasketCommand).Assembly);
                cfg.RegisterServicesFromAssembly(typeof(CreateProductCommand).Assembly);
                cfg.RegisterServicesFromAssembly(typeof(GetProductQuery).Assembly);
                //cfg.RegisterServicesFromAssembly(typeof(GetProductQuery).Assembly);
            });
            //services.AddMediatR(cfg =>
            //    cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly()));
            services.AddHttpContextAccessor();
            #endregion

            #region Validation Errors Handling
            services.Configure<ApiBehaviorOptions>(options =>
            {
                options.InvalidModelStateResponseFactory = (ActionContext) =>
                {
                    var errors = ActionContext.ModelState.Where(x => x.Value?.Errors.Count > 0)
                                            .SelectMany(x => x.Value?.Errors ?? new ModelErrorCollection())
                                            .Select(x => x.ErrorMessage).ToArray();

                    var apiValidationErrorResponse = new ApiValidationErrorResponse(errors);
                    return new BadRequestObjectResult(apiValidationErrorResponse);
                };
            });
            #endregion
            return services;
        }
    }
}
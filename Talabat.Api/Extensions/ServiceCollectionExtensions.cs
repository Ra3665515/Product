using Microsoft.OpenApi.Models;
using Talabat.Application.Interfaces;
using Talabat.Application.Services;
using Talabat.Core.Interfaces;
using Talabat.Infrastructure.Repository;

namespace Talabat.Api.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddTalabatServices(this IServiceCollection services, IConfiguration configuration)
        {
            // Base Services
            services.AddControllers();
            services.AddEndpointsApiExplorer();

            // Swagger
            services.AddSwaggerGen(c =>
            {
                c.SwaggerDoc("v1", new OpenApiInfo { Title = "Talabat API", Version = "v1" });

                // Add JWT Authentication to Swagger
                c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Description = "JWT Authorization header using the Bearer scheme",
                    Name = "Authorization",
                    In = ParameterLocation.Header,
                    Type = SecuritySchemeType.ApiKey,
                    Scheme = "Bearer"
                });

                c.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        new string[] {}
                    }
                });
            });

            // CORS
            services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });

            // Application Services
            services.AddApplicationServices(configuration);

            // Identity Services
            services.AddIdentityServices(configuration);

            // Data Services
            services.AddDataServices(configuration);

            return services;
        }
    }
}
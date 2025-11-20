//using Microsoft.AspNetCore.Identity;
//using Microsoft.EntityFrameworkCore;
//using StackExchange.Redis;
//using Swashbuckle.AspNetCore.SwaggerGen;
//using Swashbuckle.AspNetCore.SwaggerUI;
//using Talabat.Api.Extensions;
//using Talabat.Core.Identity;
//using Talabat.Core.Interfaces;
//using Talabat.Infrastructure.Context;
//using Talabat.Infrastructure.Repository;


//namespace Talabat.Api
//{
//    public class Program
//    {
//        public static async Task Main(string[] args)
//        {
//            var builder = WebApplication.CreateBuilder(args);

//            // Add services to the container.
//            builder.Services.AddControllers();

//            #region Application ConnectionString
//            builder.Services.AddDbContext<ApplicationContext>(x =>
//            {
//                x.UseSqlServer(builder.Configuration.GetConnectionString("ApplicationConnection"));
//            });
//            #endregion
//            #region Identity ConnectionString
//            builder.Services.AddDbContext<IdentityContext>(x =>
//            {
//                x.UseSqlServer(builder.Configuration.GetConnectionString("IdentityConnection"));
//            });
//            #endregion
//            #region Redis ConnectionString
//            builder.Services.AddSingleton<IConnectionMultiplexer>(x =>
//            {
//                var connection = builder.Configuration.GetConnectionString("Redis");
//                return ConnectionMultiplexer.Connect(connection);
//            });
//            #endregion

//            #region  Services
//            // Application Services
//            builder.Services.AddApplicationServices(builder.Configuration);


//          // Identity Services
//            builder.Services.AddIdentityServices(builder.Configuration);


//            // Redis Services
//            builder.Services.AddRedisServices(builder.Configuration);
//            #endregion
//            // CORS
//            builder.Services.AddCors(options =>
//            {
//                options.AddPolicy("AllowAll", policy =>
//                {
//                    policy.AllowAnyOrigin()
//                          .AllowAnyMethod()
//                          .AllowAnyHeader();
//                });
//            });

//            // Repository Pattern Registration
//            builder.Services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));


//            builder.Services.AddEndpointsApiExplorer();
//            builder.Services.AddSwaggerGen();

//            var app = builder.Build();

//            // CORS 
//            app.UseCors("AllowAll");

//            #region Automatic Database Migration and Seeding
//            using (var scope = app.Services.CreateScope())
//            {
//                var services = scope.ServiceProvider;
//                var loggerFactory = services.GetRequiredService<ILoggerFactory>();

//                try
//                {
//                    // تطبيق migrations لـ ApplicationContext
//                    var applicationDbContext = services.GetRequiredService<ApplicationContext>();
//                    var appPendingMigrations = await applicationDbContext.Database.GetPendingMigrationsAsync();

//                    if (appPendingMigrations.Any())
//                    {
//                        Console.WriteLine($"Applying {appPendingMigrations.Count()} pending migrations for ApplicationContext...");
//                        await applicationDbContext.Database.MigrateAsync();
//                        Console.WriteLine("ApplicationContext migrations applied successfully!");
//                    }

//                    // Seed data لـ ApplicationContext
//                    await ApplicationContextSeed.SeedAsync(applicationDbContext);

//                    // تطبيق migrations لـ IdentityContext
//                    var identityDbContext = services.GetRequiredService<IdentityContext>();
//                    var identityPendingMigrations = await identityDbContext.Database.GetPendingMigrationsAsync();

//                    if (identityPendingMigrations.Any())
//                    {
//                        Console.WriteLine($"Applying {identityPendingMigrations.Count()} pending migrations for IdentityContext...");
//                        await identityDbContext.Database.MigrateAsync();
//                        Console.WriteLine("IdentityContext migrations applied successfully!");
//                    }

//                    // Seed data لـ IdentityContext
//                    var userManager = services.GetRequiredService<UserManager<AppUser>>();
//                    await IdentityContextSeed.SeedAsync(userManager);

//                    Console.WriteLine("Database migration and seeding completed successfully!");
//                }
//                catch (Exception ex)
//                {
//                    var logger = loggerFactory.CreateLogger<Program>();
//                    logger.LogError(ex, "An error occurred during database migration and seeding");
//                }
//            }
//            #endregion

//            // Configure the HTTP request pipeline.

//            if (app.Environment.IsDevelopment())
//            {
//                app.UseSwagger();
//                app.UseSwaggerUI();
//            }



//            app.UseHttpsRedirection();

//            app.UseAuthentication();
//            app.UseAuthorization();

//            app.MapControllers();

//            app.Run();
//        }
//    }
//}
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Talabat.Api.Extensions;
using Talabat.Core.Identity;
using Talabat.Infrastructure.Context;

namespace Talabat.Api
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // ✅ Add all services in one line
            builder.Services.AddTalabatServices(builder.Configuration);

            var app = builder.Build();

            // ✅ CORS أولاً
            app.UseCors("AllowAll");

            // ✅ Swagger Configuration
            if (app.Environment.IsDevelopment())
            {
                app.UseSwagger();
                app.UseSwaggerUI(c =>
                {
                    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Talabat API V1");
                    c.RoutePrefix = "swagger";
                });

                Console.WriteLine("🔄 Swagger is enabled at: /swagger");
            }

            // ✅ Database Migration
            await ApplyMigrationsAndSeedData(app);

            app.UseHttpsRedirection();
            app.UseAuthentication();
            app.UseAuthorization();
            app.MapControllers();

            Console.WriteLine("🚀 Application started successfully!");
            Console.WriteLine("🌐 Available URLs:");
            Console.WriteLine("   - https://localhost:7012/swagger");
            Console.WriteLine("   - http://localhost:5012/swagger");

            app.Run();
        }

        private static async Task ApplyMigrationsAndSeedData(WebApplication app)
        {
            using var scope = app.Services.CreateScope();
            var services = scope.ServiceProvider;
            var loggerFactory = services.GetRequiredService<ILoggerFactory>();

            try
            {
                Console.WriteLine("🔄 Starting database migration...");

                // Application Context
                var applicationContext = services.GetRequiredService<ApplicationContext>();
                await ApplyMigrationsAsync(applicationContext, "ApplicationContext");
                await ApplicationContextSeed.SeedAsync(applicationContext);

                // Identity Context
                var identityContext = services.GetRequiredService<IdentityContext>();
                await ApplyMigrationsAsync(identityContext, "IdentityContext");

                var userManager = services.GetRequiredService<UserManager<AppUser>>();
                var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
                await IdentityContextSeed.SeedAsync(userManager, roleManager);

                Console.WriteLine("Database migration completed successfully!");
            }
            catch (Exception ex)
            {
                var logger = loggerFactory.CreateLogger<Program>();
                logger.LogError(ex, " Error during database migration");
            }
        }

        private static async Task ApplyMigrationsAsync(DbContext context, string contextName)
        {
            var pendingMigrations = await context.Database.GetPendingMigrationsAsync();

            if (pendingMigrations.Any())
            {
                Console.WriteLine($"🔄 Applying {pendingMigrations.Count()} migrations for {contextName}...");
                await context.Database.MigrateAsync();
                Console.WriteLine($"✅ {contextName} migrations applied!");
            }
            else
            {
                Console.WriteLine($"✅ No pending migrations for {contextName}");
            }
        }
    }
}
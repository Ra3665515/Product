using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Identity;

namespace Talabat.Infrastructure.Context
{
    public static class IdentityContextSeed
    {
        public static async Task SeedAsync(UserManager<AppUser> userManager, RoleManager<IdentityRole> roleManager)
        {
            if (!await roleManager.RoleExistsAsync("Admin"))
                await roleManager.CreateAsync(new IdentityRole("Admin"));

            if (!await roleManager.RoleExistsAsync("Customer"))
                await roleManager.CreateAsync(new IdentityRole("Customer"));

            if (await userManager.FindByEmailAsync("admin@talabat.com") == null)
            {
                var admin = new AppUser
                {
                    DisplayName = "System Admin",
                    Email = "admin@talabat.com",
                    UserName = "admin",
                    PhoneNumber = "01000000000"
                };

                await userManager.CreateAsync(admin, "Admin123!");
                await userManager.AddToRoleAsync(admin, "Admin");
            }
            
            if (!userManager.Users.Any(u => u.Email != "admin@talabat.com"))
            {
                var user = new AppUser
                {
                    DisplayName = "Ali",
                    Email = "A@gmail.com",
                    UserName = "Ali99",
                    PhoneNumber = "012345"
                };

                await userManager.CreateAsync(user, "R@a12345");
                await userManager.AddToRoleAsync(user, "Customer");
            }
        }
    }
}
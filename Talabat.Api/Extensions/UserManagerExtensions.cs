using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using Talabat.Core.Identity;

namespace Talabat.Api.Extensions
{
    public static class UserManagerExtensions
    {
        public static async Task<AppUser?> FindUserWithAddressByEmailAsync(this UserManager<AppUser> userManager, ClaimsPrincipal currentUser)
        {
            var email = currentUser.FindFirstValue(ClaimTypes.Email);
            if (string.IsNullOrEmpty(email))
                return null;

            return await userManager.Users
                .Include(x => x.UserAddress)
                .FirstOrDefaultAsync(x => x.Email == email);
        }

        public static async Task<AppUser?> FindUserByEmailAsync(this UserManager<AppUser> userManager, ClaimsPrincipal currentUser)
        {
            var email = currentUser.FindFirstValue(ClaimTypes.Email);
            if (string.IsNullOrEmpty(email))
                return null;

            return await userManager.FindByEmailAsync(email);
        }
    }
}
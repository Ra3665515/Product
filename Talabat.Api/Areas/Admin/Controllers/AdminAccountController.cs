using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Talabat.Application.DTOs.Identity;
using Talabat.Application.Interfaces;
using Talabat.Core.Identity;

namespace Talabat.Api.Areas.Admin.Controllers
{
   
    [Area("Admin")]
    [Route("api/admin/[controller]")]
    [ApiController]
    //[Authorize(Roles = "Admin")] 
    public class AdminAccountController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly ITokenService _tokenService;

        public AdminAccountController(
            UserManager<AppUser> userManager,
            ITokenService tokenService)
        {
            _userManager = userManager;
            _tokenService = tokenService;
        }

        [HttpPost("create-admin")]
        public async Task<ActionResult<UserDTO>> CreateAdminUser(RegisterDTO register)
        {
            // validation
            if (!register.IsAgree)
                return BadRequest(new { Errors = new[] { "You have to agree to the Terms & Conditions." } });

            // check if user already exists
            var existingUser = await _userManager.FindByEmailAsync(register.Email);
            if (existingUser != null)
                return BadRequest(new { Errors = new[] { "Email already exists." } });

            // create new user
            var user = new AppUser
            {
                DisplayName = register.DisplayName,
                Email = register.Email,
                UserName = register.Email.Split('@')[0],
                PhoneNumber = register.PhoneNumber
            };

            var result = await _userManager.CreateAsync(user, register.Password);
            if (!result.Succeeded)
                return BadRequest(new { Errors = result.Errors.Select(e => e.Description) });

            // Add to Admin role
            await _userManager.AddToRoleAsync(user, "Admin");

            var token = await _tokenService.GetToken(user);

            var userDTO = new UserDTO
            {
                DisplayName = user.DisplayName,
                Email = user.Email,
                PhoneNumber = user.PhoneNumber,
                Authorization = new TokenDTO
                {
                    Token = token.Token,
                    RefreshToken = token.RefreshToken
                }
            };

            return Ok(userDTO);
        }

        [HttpGet("all-admins")]
        public async Task<ActionResult> GetAllAdmins()
        {
            var admins = await _userManager.GetUsersInRoleAsync("Admin");
            return Ok(admins.Select(a => new {
                a.DisplayName,
                a.Email,
                a.PhoneNumber
            }));
        }
    }
}

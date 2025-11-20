using AutoMapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Talabat.Api.Errors;
using Talabat.Api.Extensions;
using Talabat.Application.DTOs.Identity;
using Talabat.Application.DTOs.Order;
using Talabat.Application.Interfaces;
using Talabat.Core.Identity;
using Talabat.Core.Interfaces;

namespace Talabat.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AccountController : ControllerBase
    {
        private readonly UserManager<AppUser> _userManager;
        private readonly SignInManager<AppUser> _signInManager;
        private readonly IMapper _mapper;
        private readonly ITokenService _tokenService;

        public AccountController(
            UserManager<AppUser> userManager,
            SignInManager<AppUser> signInManager,
            IMapper mapper,
            ITokenService tokenService)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _mapper = mapper;
            _tokenService = tokenService;
        }

        #region Register
        [HttpPost("register")]
        public async Task<ActionResult<UserDTO>> Register(RegisterDTO register)
        {
            if (!register.IsAgree)
                return BadRequest(new { Errors = new[] { "You have to agree to the Terms & Conditions." } });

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
            await _userManager.AddToRoleAsync(user, "Customer");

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
        #endregion

        #region Login
        [HttpPost("login")]
        public async Task<ActionResult<UserDTO>> Login(LoginDTO login)
        {
            // البحث عن المستخدم بالبريد
            var user = await _userManager.FindByEmailAsync(login.Email);
            if (user == null)
                return Unauthorized(new { Message = "Invalid username or password" });

            // التحقق من كلمة المرور
            var isPasswordValid = await _userManager.CheckPasswordAsync(user, login.Password);
            if (!isPasswordValid)
                return Unauthorized(new { Message = "Invalid username or password" });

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
        #endregion

        #region RefreshToken
        [HttpPost("refresh-token")]
        public async Task<ActionResult<TokenDTO>> RefreshToken(TokenDTO tokenDto)
        {
            var result = await _tokenService.GetRefreshToken(tokenDto);
            if (result == null)
                return BadRequest(new { Message = "Invalid RefreshToken." });

            return Ok(new TokenDTO
            {
                Token = result.Token,
                RefreshToken = result.RefreshToken
            });
        }
        #endregion
    }
}
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.DTOs.Identity;
using Talabat.Core.Identity;

namespace Talabat.Application.Interfaces
{
    public interface ITokenService
    {
        Task<TokenDTO> GetToken(AppUser user);
        Task<TokenDTO?> GetRefreshToken(TokenDTO token);
    }

}

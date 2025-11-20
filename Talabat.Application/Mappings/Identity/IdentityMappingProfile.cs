using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.DTOs.Identity;
using Talabat.Core.Identity;

namespace Talabat.Application.Mappings.Identity
{
    public class IdentityMappingProfile : Profile
    {
        public IdentityMappingProfile()
    {
        #region RegisterDTO -> AppUser
        CreateMap<RegisterDTO, AppUser>()
            .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.DisplayName, opt => opt.MapFrom(src => src.DisplayName))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber));
            #endregion
   

        #region AppUser -> UserDTO
            CreateMap<AppUser, UserDTO>()
            .ForMember(dest => dest.DisplayName, opt => opt.MapFrom(src => src.DisplayName))
            .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
            .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber));
        #endregion

        #region UserAddressDTO -> AppUserAddress
        CreateMap<UserAddressDTO, AppUserAddress>()
            .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Street))
            .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.City))
            .ForMember(dest => dest.Country, opt => opt.MapFrom(src => src.Country));
        #endregion

        #region AppUserAddress -> UserAddressDTO
        CreateMap<AppUserAddress, UserAddressDTO>()
            .ForMember(dest => dest.Street, opt => opt.MapFrom(src => src.Street))
            .ForMember(dest => dest.City, opt => opt.MapFrom(src => src.City))
            .ForMember(dest => dest.Country, opt => opt.MapFrom(src => src.Country));
        #endregion
    }
}
}

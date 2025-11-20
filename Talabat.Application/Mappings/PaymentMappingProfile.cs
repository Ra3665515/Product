using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.DTOs.Payments;
using Talabat.Application.Payments;


namespace Talabat.Application.Mappings
{
    public class PaymentMappingProfile : Profile
    {
        public PaymentMappingProfile()
        {
            CreateMap<ProcessPaymentDto, PaymentRequest>()
                .ForMember(dest => dest.AdditionalData, opt => opt.MapFrom(src => src.PaymentData));

            CreateMap<PaymentResult, PaymentResponseDto>();
        }
    }
}

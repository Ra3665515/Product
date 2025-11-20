using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.DTOs.Redis;
using Talabat.Application.MediatorDesignPattern.Commands.Redis;
using Talabat.Core.Entities.Redis;

namespace Talabat.Application.Mappings.Redis
{
    public class BasketProfile : Profile
    {
        public BasketProfile()
        {
            CreateMap<CustomerBasket, BasketDto>()
                .ForMember(dest => dest.PaymentMethod,
                           opt => opt.MapFrom(src => src.ClientSecret != null ? "Paid" : "Not Paid"))
                .ForMember(dest => dest.DeliveryMethodName,
                           opt => opt.MapFrom(src => src.DeliveryMethodId.HasValue ? "Standard Delivery" : "No Delivery Method"));
                //.ForMember(dest => dest.ShippingDescription,
                //           opt => opt.MapFrom(src => src.ShippingPrice > 0 ? $"Shipping: {src.ShippingPrice}" : "Free Shipping"))
                //.ReverseMap();
            CreateMap<BasketItem, BasketItemDto>().ReverseMap();

            CreateMap<CreateBasketDto, CreateBasketCommand>()
                .ForMember(dest => dest.BasketId, opt => opt.MapFrom(src => src.BasketId))
                .ForMember(dest => dest.Items, opt => opt.MapFrom(src => src.Items));

            CreateMap<AddItemToBasketDto, BasketItem>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.ProductId));
        }
    }
}

using AutoMapper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.DTOs.Order;
using Talabat.Application.DTOs.Payments;
using Talabat.Core.Entities.Application.Orders;

namespace Talabat.Application.Mappings
{
  
        public class OrderMappingProfile : Profile
        {
            public OrderMappingProfile()
            {
                CreateMap<Order, OrderDto>()
                    .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()))
                    .ForMember(d => d.SubTotal, o => o.MapFrom(s => s.GetTotal()));

                CreateMap<Order, OrderToReturnDto>()
                    .ForMember(d => d.DeliveryMethod,
                        o => o.MapFrom(s => s.DeliveryMethod != null ? s.DeliveryMethod.ShortName : string.Empty))
                    .ForMember(d => d.ShippingPrice,
                        o => o.MapFrom(s => s.DeliveryMethod != null ? s.DeliveryMethod.Cost : 0))
                    .ForMember(d => d.Total, o => o.MapFrom(s => s.GetTotal()))
                    .ForMember(d => d.Status, o => o.MapFrom(s => s.Status.ToString()))
                    .ForMember(d => d.OrderItems, o => o.MapFrom(s => s.OrderItems))
                    .ForMember(d => d.PaymentMethodId, o => o.MapFrom(s => s.PaymentMethodId))
                    .ForMember(d => d.ShippingAddress, o => o.MapFrom(s => s.ShippingAddress ?? new ShippingAddress()));

                CreateMap<OrderItem, OrderItemDto>();

            CreateMap<ShippingAddress, ShippingAddressDto>().ReverseMap();
            CreateMap<DeliveryMethod, DeliveryMethodDto>();

            CreateMap<PaymentMethod, PaymentMethodDto>();
            CreateMap<ShippingAddress, AddressDto>().ReverseMap();
            }
        }
    }

using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.DTOs.Order;
using Talabat.Application.DTOs.Payments;
using Talabat.Core.Entities.Application.Orders;

namespace Talabat.Application.MediatorDesignPattern.Commands.OrderCommands
{
    public class CreateOrderCommand : IRequest<OrderDto>
    {
        public string BuyerEmail { get; set; }
        public string BasketId { get; set; }
        public int DeliveryMethodId { get; set; }
        public int PaymentMethodId { get; set; }
        public ShippingAddressDto ShippingAddress { get; set; }
        public List<OrderItemDto> Items { get; set; }
    }
}

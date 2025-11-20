using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.DTOs.Order;
using Talabat.Core.Entities.Application.Orders;

namespace Talabat.Application.MediatorDesignPattern.Commands.OrderCommands
{
    public class UpdateOrderStatusCommand : IRequest<bool>
    {
        public int OrderId { get; set; }
        public OrderStatus Status { get; set; }
        public string PaymentIntentId { get; set; }
    }
}

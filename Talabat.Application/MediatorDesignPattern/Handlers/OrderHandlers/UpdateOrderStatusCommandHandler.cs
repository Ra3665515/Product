using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.DTOs.Order;
using Talabat.Application.MediatorDesignPattern.Commands.OrderCommands;
using Talabat.Core.Entities.Application.Orders;
using Talabat.Core.Interfaces;

namespace Talabat.Application.MediatorDesignPattern.Handlers.OrderHandlers
{
    public class UpdateOrderStatusCommandHandler : IRequestHandler<UpdateOrderStatusCommand, bool>
    {
        private readonly IGenericRepository<Order> _orderRepo;

        public UpdateOrderStatusCommandHandler(IGenericRepository<Order> orderRepo)
        {
            _orderRepo = orderRepo;
        }

        public async Task<bool> Handle(UpdateOrderStatusCommand request, CancellationToken cancellationToken)
        {
            var order = await _orderRepo.GetByIdAsync(request.OrderId);
            if (order == null) return false;

            order.Status = request.Status;
            order.PaymentIntentId = request.PaymentIntentId;

            await _orderRepo.UpdateAsync(order);
            return true;
        }
    }
}

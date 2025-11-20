using AutoMapper;
using MediatR;
using System.Net;
using Talabat.Application.DTOs.Order;
using Talabat.Application.Interfaces;
using Talabat.Application.MediatorDesignPattern.Commands.OrderCommands;
using Talabat.Core.Entities.Application.Orders;
using Talabat.Core.Entities.Application.Products;
using Talabat.Core.Interfaces;
using DeliveryMethod = Talabat.Core.Entities.Application.Orders.DeliveryMethod;
using Order = Talabat.Core.Entities.Application.Orders.Order;
using OrderItem = Talabat.Core.Entities.Application.Orders.OrderItem;
using ShippingAddress = Talabat.Core.Entities.Application.Orders.ShippingAddress;

namespace Talabat.Application.MediatorDesignPattern.Handlers.OrderHandlers
{
    public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, OrderDto>
    {
        private readonly IGenericRepository<Order> _orderRepo;
        private readonly IGenericRepository<DeliveryMethod> _deliveryMethodRepo;
        private readonly IPaymentMethodService _paymentMethodService; 
        private readonly IMapper _mapper;

        public CreateOrderCommandHandler(
            IGenericRepository<Order> orderRepo,
            IGenericRepository<DeliveryMethod> deliveryMethodRepo,
            IPaymentMethodService paymentMethodService,
            IMapper mapper)
        {
            _orderRepo = orderRepo;
            _deliveryMethodRepo = deliveryMethodRepo;
            _paymentMethodService = paymentMethodService;
            _mapper = mapper;
        }

        public async Task<OrderDto> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
        {
            var deliveryMethod = await _deliveryMethodRepo.GetByIdAsync(request.DeliveryMethodId);
            if (deliveryMethod == null)
                throw new Exception("Delivery method not found");

            var isValidPaymentMethod = await _paymentMethodService.IsPaymentMethodValidAsync(request.PaymentMethodId);
            if (!isValidPaymentMethod)
                throw new Exception("Payment method not found");

            var subtotal = request.Items.Sum(item => item.Price * item.Quantity);

            var order = new Order
            {
                BuyerEmail = request.BuyerEmail,
                OrderDate = DateTimeOffset.UtcNow,
                ShippingAddress = _mapper.Map<ShippingAddress>(request.ShippingAddress),
                DeliveryMethodId = request.DeliveryMethodId,
                DeliveryMethod = deliveryMethod,
                PaymentMethodId = request.PaymentMethodId, 
                OrderItems = request.Items.Select(item => new OrderItem
                {
                    Product = new OrderItemProduct(item.ProductId, item.ProductName, item.PictureUrl),
                    Price = item.Price,
                    Quantity = item.Quantity
                }).ToList(),
                SubTotal = subtotal,
                PaymentIntentId = $"pay_{Guid.NewGuid():N}",
                Status = OrderStatus.Pending
            };

            var createdOrder = await _orderRepo.AddAsync(order);

            var orderDto = _mapper.Map<OrderDto>(createdOrder);
            orderDto.PaymentMethod = _paymentMethodService.GetPaymentMethodName(request.PaymentMethodId);

            return orderDto;
        }
    }
  
}

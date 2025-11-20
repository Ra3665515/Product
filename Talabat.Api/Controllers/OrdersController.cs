using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Talabat.Application.DTOs.Order;
using Talabat.Application.DTOs.Payments;
using Talabat.Application.Interfaces;
using Talabat.Application.MediatorDesignPattern.Commands.OrderCommands;
using Talabat.Application.MediatorDesignPattern.Queries.OrderQueries;
using Talabat.Core.Entities.Application.Orders;

namespace Talabat.Api.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    [Authorize(Roles = "Customer")]
    public class OrdersController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ICurrentUserService _currentUserService;
        private readonly IPaymentService _paymentService;
        private readonly IPaymentMethodService _paymentMethodService; // ← إضافة الـ Service

        public OrdersController(
            IMediator mediator,
            ICurrentUserService currentUserService,
            IPaymentService paymentService,
            IPaymentMethodService paymentMethodService) // ← إضافة الـ Service
        {
            _mediator = mediator;
            _currentUserService = currentUserService;
            _paymentService = paymentService;
            _paymentMethodService = paymentMethodService;
        }

        [HttpPost]
        public async Task<ActionResult<OrderDto>> CreateOrder([FromBody] CreateOrderDto createOrderDto)
        {
            try
            {
                var buyerEmail = _currentUserService.GetUserEmailRequired();

                var command = new CreateOrderCommand
                {
                    BasketId = createOrderDto.BasketId,
                    DeliveryMethodId = createOrderDto.DeliveryMethodId,
                    PaymentMethodId = createOrderDto.PaymentMethodId,
                    ShippingAddress = createOrderDto.ShippingAddress,
                    Items = createOrderDto.Items,
                    BuyerEmail = buyerEmail
                };

                var orderResult = await _mediator.Send(command);

                var paymentMethodName = _paymentMethodService.GetPaymentMethodName(createOrderDto.PaymentMethodId);

                var paymentRequest = new PaymentRequest
                {
                    PaymentMethod = paymentMethodName,
                    OrderId = orderResult.Id,
                    CustomerEmail = buyerEmail,
                    AdditionalData = new Dictionary<string, object>()
                };

                var paymentResult = await _paymentService.ProcessPaymentAsync(paymentRequest);

                if (paymentResult.IsSuccess)
                {
                    var updateCommand = new UpdateOrderStatusCommand
                    {
                        OrderId = orderResult.Id,
                        Status = OrderStatus.PaymentReceived,
                        PaymentIntentId = paymentResult.TransactionId
                    };
                    await _mediator.Send(updateCommand);

                    var getOrderQuery = new GetOrderByIdQuery
                    {
                        OrderId = orderResult.Id,
                        BuyerEmail = buyerEmail
                    };
                    var updatedOrder = await _mediator.Send(getOrderQuery);
                    return Ok(updatedOrder);
                }
                else
                {
                    var updateCommand = new UpdateOrderStatusCommand
                    {
                        OrderId = orderResult.Id,
                        Status = OrderStatus.PaymentFailed
                    };
                    await _mediator.Send(updateCommand);

                    var getOrderQuery = new GetOrderByIdQuery
                    {
                        OrderId = orderResult.Id,
                        BuyerEmail = buyerEmail
                    };
                    var failedOrder = await _mediator.Send(getOrderQuery);

                    return BadRequest(new
                    {
                        message = "Payment failed",
                        order = failedOrder,
                        paymentError = paymentResult.Message
                    });
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<OrderDto>>> GetOrdersForUser()
        {
            try
            {
                var buyerEmail = _currentUserService.GetUserEmailRequired();

                var query = new GetOrdersForUserQuery
                {
                    BuyerEmail = buyerEmail
                };

                var result = await _mediator.Send(query);
                return Ok(result);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
        }

        [HttpGet("payment-methods")]
        public async Task<ActionResult<IReadOnlyList<PaymentMethodDto>>> GetPaymentMethods()
        {
            try
            {
                var methods = await _paymentMethodService.GetActivePaymentMethodsAsync();
                return Ok(methods);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}

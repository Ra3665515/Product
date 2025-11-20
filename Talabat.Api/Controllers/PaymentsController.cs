using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using Talabat.Application.DTOs.Payments;
using Talabat.Application.Interfaces;
using Talabat.Application.Services;
using Talabat.Core.Entities.Application.Orders;




namespace Talabat.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PaymentsController : ControllerBase
    {
        private readonly IPaymentService _paymentService;
        private readonly IPaymentMethodService _paymentMethodService;

        public PaymentsController(IPaymentService paymentService, IPaymentMethodService paymentMethodService)
        {
            _paymentService = paymentService;
            _paymentMethodService = paymentMethodService;
        }

        [HttpPost("process")]
        public async Task<ActionResult<PaymentResponseDto>> ProcessPayment([FromBody] ProcessPaymentDto request)
        {
            var paymentRequest = new PaymentRequest
            {
                PaymentMethod = request.PaymentMethod,
                //Amount = request.Amount,
                OrderId = request.OrderId,
                CustomerEmail = request.CustomerEmail,
                AdditionalData = request.PaymentData ?? new Dictionary<string, object>()
            };

            var result = await _paymentService.ProcessPaymentAsync(paymentRequest);

            var response = new PaymentResponseDto
            {
                IsSuccess = result.IsSuccess,
                TransactionId = result.TransactionId,
                Message = result.Message,
                ProcessedAt = result.ProcessedAt,
                Metadata = result.Metadata
            };

            if (!result.IsSuccess)
                return BadRequest(response);

            return Ok(response);
        }

        [HttpGet("available-methods")]
        public ActionResult<List<PaymentMethodInfoDto>> GetAvailablePaymentMethods()
        {
            try
            {
                var paymentMethods = _paymentService.GetPaymentMethodsInfo();
                return Ok(paymentMethods);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

    }
}
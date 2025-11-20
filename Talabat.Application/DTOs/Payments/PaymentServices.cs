using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.Payments;

namespace Talabat.Application.DTOs.Payments
{

    public interface IPaymentGateway
    {
        Task<GatewayResponse> ProcessCreditCardAsync(PaymentRequest request);
    }

    public interface IPayPalService
    {
        Task<PayPalResponse> CreatePaymentAsync(PaymentRequest request);
    }

   
    public class GatewayResponse
    {
        public bool IsSuccessful { get; set; }
        public string TransactionId { get; set; }
        public string Message { get; set; }
        public string RawResponse { get; set; }
    }

    public class PayPalResponse
    {
        public bool IsApproved { get; set; }
        public string PaymentId { get; set; }
        public string Status { get; set; }
        public string RedirectUrl { get; set; }
    }
}

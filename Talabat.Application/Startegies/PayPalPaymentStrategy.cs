using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.DTOs.Payments;
using Talabat.Application.Interfaces;
using Talabat.Application.Payments;

namespace Talabat.Application.Startegies
{
    public class PayPalPaymentStrategy : IPaymentStrategy
    {
        public async Task<PaymentResult> ProcessPaymentAsync(PaymentRequest request)
        {
            try
            {
                await Task.Delay(800);

                var paymentId = $"PP_{Guid.NewGuid():N}";

                return new PaymentResult
                {
                    IsSuccess = true,
                    TransactionId = paymentId,
                    Message = "PayPal payment completed",
                    Metadata = new Dictionary<string, object>
                    {
                        { "PaymentMethod", "PayPal" },
                        { "PayPalPaymentId", paymentId }
                    }
                };
            }
            catch (Exception ex)
            {
                return new PaymentResult
                {
                    IsSuccess = false,
                    Message = $"PayPal payment failed: {ex.Message}"
                };
            }
        }

        public bool IsSupported(string paymentMethod)
        {
            return paymentMethod.ToLower() == "paypal";
        }
    }

}

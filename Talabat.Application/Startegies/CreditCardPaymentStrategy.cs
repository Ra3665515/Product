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
    public class CreditCardPaymentStrategy : IPaymentStrategy
    {
        public async Task<PaymentResult> ProcessPaymentAsync(PaymentRequest request)
        {
            try
            {
                await Task.Delay(1000);

                var transactionId = $"CC_{Guid.NewGuid():N}";

                return new PaymentResult
                {
                    IsSuccess = true,
                    TransactionId = transactionId,
                    Message = "Credit card payment processed successfully",
                    Metadata = new Dictionary<string, object>
                    {
                        { "PaymentMethod", "CreditCard" },
                        { "Gateway", "Stripe" },
                        { "CardType", "Visa" }
                    }
                };
            }
            catch (Exception ex)
            {
                return new PaymentResult
                {
                    IsSuccess = false,
                    Message = $"Credit card payment failed: {ex.Message}"
                };
            }
        }

        public bool IsSupported(string paymentMethod)
        {
            return paymentMethod.ToLower() switch
            {
                "creditcard" => true,
                "visa" => true,
                "mastercard" => true,
                "amex" => true,
                _ => false
            };
        }
    }



}

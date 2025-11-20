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
    public class VodafoneCashPaymentStrategy : IPaymentStrategy
    {
        public async Task<PaymentResult> ProcessPaymentAsync(PaymentRequest request)
        {
            try
            {
                var phoneNumber = request.AdditionalData.ContainsKey("PhoneNumber")
                    ? request.AdditionalData["PhoneNumber"].ToString()
                    : "N/A";

                await Task.Delay(1200);

                var transactionId = $"VODA_{Guid.NewGuid():N}";

                return new PaymentResult
                {
                    IsSuccess = true,
                    TransactionId = transactionId,
                    Message = "Payment initiated via Vodafone Cash",
                    Metadata = new Dictionary<string, object>
                    {
                        { "PaymentMethod", "VodafoneCash" },
                        { "PhoneNumber", phoneNumber }
                    }
                };
            }
            catch (Exception ex)
            {
                return new PaymentResult
                {
                    IsSuccess = false,
                    Message = $"Vodafone Cash payment failed: {ex.Message}"
                };
            }
        }

        public bool IsSupported(string paymentMethod)
        {
            return paymentMethod.ToLower() switch
            {
                "vodafonecash" => true,
                "vodacash" => true,
                _ => false
            };
        }
    }

}

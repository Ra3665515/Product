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
    public class BankTransferPaymentStrategy : IPaymentStrategy
    {
        public async Task<PaymentResult> ProcessPaymentAsync(PaymentRequest request)
        {
            try
            {
                await Task.Delay(600);

                var referenceNumber = $"BANK_{DateTime.UtcNow:yyyyMMdd}_{Guid.NewGuid():N.Substring(0, 8)}";

                return new PaymentResult
                {
                    IsSuccess = true,
                    TransactionId = referenceNumber,
                    Message = "Bank transfer instructions sent",
                    Metadata = new Dictionary<string, object>
                    {
                        { "PaymentMethod", "BankTransfer" },
                        { "ReferenceNumber", referenceNumber }
                    }
                };
            }
            catch (Exception ex)
            {
                return new PaymentResult
                {
                    IsSuccess = false,
                    Message = $"Bank transfer failed: {ex.Message}"
                };
            }
        }

        public bool IsSupported(string paymentMethod)
        {
            return paymentMethod.ToLower() switch
            {
                "banktransfer" => true,
                "bank" => true,
                _ => false
            };
        }
    }

}

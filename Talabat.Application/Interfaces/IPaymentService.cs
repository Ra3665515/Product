using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.DTOs.Payments;
using Talabat.Application.Payments;

namespace Talabat.Application.Interfaces
{
    public interface IPaymentService
    {

        Task<PaymentResult> ProcessPaymentAsync(PaymentRequest request);
        List<string> GetSupportedPaymentMethods();
        Dictionary<string, List<string>> GetAvailablePaymentMethods();
        List<PaymentMethodInfoDto> GetPaymentMethodsInfo();



    }
}

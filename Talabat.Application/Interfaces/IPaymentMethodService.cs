using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entities.Application.Orders;

namespace Talabat.Application.Interfaces
{
    public interface IPaymentMethodService
    {
        string GetPaymentMethodName(int paymentMethodId);

        Task<IReadOnlyList<PaymentMethod>> GetActivePaymentMethodsAsync();
        Task<PaymentMethod> GetPaymentMethodByIdAsync(int id);
        Task<bool> IsPaymentMethodValidAsync(int paymentMethodId);
    }
}

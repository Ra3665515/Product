using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.Interfaces;
using Talabat.Core.Entities.Application.Orders;
using Talabat.Core.Interfaces;

namespace Talabat.Application.Services
{
    public class PaymentMethodService : IPaymentMethodService
    {
        private readonly IUnitOfWork _unitOfWork;

        public PaymentMethodService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IReadOnlyList<PaymentMethod>> GetActivePaymentMethodsAsync()
        {
            var methods = await _unitOfWork.Repository<PaymentMethod>().GetAllAsync();
            return methods.Where(m => m.IsActive).ToList();
        }

        public async Task<PaymentMethod> GetPaymentMethodByIdAsync(int id)
        {
            return await _unitOfWork.Repository<PaymentMethod>().GetByIdAsync(id);
        }

        public async Task<bool> IsPaymentMethodValidAsync(int paymentMethodId)
        {
            var method = await GetPaymentMethodByIdAsync(paymentMethodId);
            return method != null && method.IsActive;
        }
        public string GetPaymentMethodName(int paymentMethodId)
        {
            return paymentMethodId switch
            {
                1 => "CreditCard",
                2 => "PayPal",
                3 => "VodafoneCash",
                4 => "BankTransfer",
                _ => "Unknown"
            };
        }

    }
}

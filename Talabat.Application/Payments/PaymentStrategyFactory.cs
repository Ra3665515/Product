using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.Interfaces;

namespace Talabat.Application.Payments
{
    public class PaymentStrategyFactory : IPaymentStrategyFactory
    {
        private readonly IEnumerable<IPaymentStrategy> _strategies;

        public PaymentStrategyFactory(IEnumerable<IPaymentStrategy> strategies)
        {
            _strategies = strategies;
        }

        public IPaymentStrategy Create(string paymentMethod)
        {
            var strategy = _strategies.FirstOrDefault(s => s.IsSupported(paymentMethod));

            if (strategy == null)
                throw new NotSupportedException($"Payment method '{paymentMethod}' is not supported");

            return strategy;
        }
    }

}

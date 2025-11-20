using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.DTOs.Payments;
using Talabat.Application.Interfaces;

namespace Talabat.Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IPaymentStrategyFactory _strategyFactory;
        private readonly ILogger<PaymentService> _logger;
        private readonly IEnumerable<IPaymentStrategy> _paymentStrategies;

        public PaymentService(
            IPaymentStrategyFactory strategyFactory,
            ILogger<PaymentService> logger,
            IEnumerable<IPaymentStrategy> paymentStrategies) // ← إضافة هذا
        {
            _strategyFactory = strategyFactory;
            _logger = logger;
            _paymentStrategies = paymentStrategies;
        }

        public async Task<PaymentResult> ProcessPaymentAsync(PaymentRequest request)
        {
            try
            {
                _logger.LogInformation($"Processing payment for order {request.OrderId} using {request.PaymentMethod}");

                var strategy = _strategyFactory.Create(request.PaymentMethod);
                var result = await strategy.ProcessPaymentAsync(request);

                _logger.LogInformation($"Payment processed. Success: {result.IsSuccess}");

                return result;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, $"Error processing payment");
                return new PaymentResult
                {
                    IsSuccess = false,
                    Message = ex.Message
                };
            }
        }

        public List<string> GetSupportedPaymentMethods()
        {
            return new List<string>
        {
            "CreditCard", "PayPal", "VodafoneCash", "BankTransfer"
        };
        }
        public List<PaymentMethodInfoDto> GetPaymentMethodsInfo()
        {
            var paymentMethodsInfo = new List<PaymentMethodInfoDto>();

            foreach (var strategy in _paymentStrategies)
            {
                var strategyType = strategy.GetType();
                var strategyName = strategyType.Name;
                var mainMethod = strategyName.Replace("PaymentStrategy", "");

                var supportedNames = new List<string>();
                var testNames = new List<string>
        {
            "CreditCard", "Visa", "MasterCard", "Amex",
            "PayPal",
            "VodafoneCash", "VodaCash",
            "BankTransfer", "Bank"
        };

                foreach (var name in testNames)
                {
                    if (strategy.IsSupported(name))
                    {
                        supportedNames.Add(name);
                    }
                }

                var description = mainMethod switch
                {
                    "CreditCard" => "Credit Card Payments (Visa, MasterCard, Amex)",
                    "PayPal" => "PayPal Digital Wallet",
                    "VodafoneCash" => "Vodafone Cash Mobile Payments",
                    "BankTransfer" => "Bank Transfer Payments",
                    _ => "Payment Method"
                };

                paymentMethodsInfo.Add(new PaymentMethodInfoDto
                {
                    StrategyName = strategyName,
                    MainMethod = mainMethod,
                    SupportedNames = supportedNames,
                    Description = description
                });
            }

            return paymentMethodsInfo;
        }

        public Dictionary<string, List<string>> GetAvailablePaymentMethods()
        {
            var availableMethods = new Dictionary<string, List<string>>();

            foreach (var strategy in _paymentStrategies)
            {
                // نجمع كل الأسماء المدعومة لكل إستراتيجية
                var supportedMethods = new List<string>();

                // نختبر الأسماء المعروفة علشان نعرف إيه اللي مدعوم
                var testNames = new List<string>
            {
                "CreditCard", "Visa", "MasterCard", "Amex",
                "PayPal",
                "VodafoneCash", "VodaCash",
                "BankTransfer", "Bank"
            };

                foreach (var name in testNames)
                {
                    if (strategy.IsSupported(name))
                    {
                        supportedMethods.Add(name);
                    }
                }

                var strategyType = strategy.GetType().Name;
                var paymentType = strategyType.Replace("PaymentStrategy", "");

                availableMethods[paymentType] = supportedMethods;
            }

            return availableMethods;
        }

    }
}

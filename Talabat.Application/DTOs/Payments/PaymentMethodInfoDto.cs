using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Talabat.Application.DTOs.Payments
{
    public class PaymentMethodInfoDto
    {
        public string StrategyName { get; set; }
        public string MainMethod { get; set; }
        public List<string> SupportedNames { get; set; }
        public string Description { get; set; }
    }
}

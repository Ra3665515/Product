using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Talabat.Application.DTOs.Payments
{


    public class PaymentResponseDto
    {
        public bool IsSuccess { get; set; }
        public string TransactionId { get; set; }
        public string Message { get; set; }
        public DateTime ProcessedAt { get; set; }
        public Dictionary<string, object> Metadata { get; set; } = new();
        public int? PaymentMethodId { get; set; }
        public string PaymentMethodName { get; set; }
    }
}

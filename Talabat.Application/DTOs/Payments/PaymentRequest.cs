using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Talabat.Application.DTOs.Payments
{
    public class PaymentRequest
    {
        public string PaymentMethod { get; set; }
       
        public int OrderId { get; set; }
        public string CustomerEmail { get; set; }
        public Dictionary<string, object> AdditionalData { get; set; } = new();
    }

}

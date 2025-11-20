using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Talabat.Application.DTOs.Redis
{
    public class UpdateShippingDto
    {
        public string PaymentIntent { get; set; }
        public int DeliveryMethodName { get; set; }
        public decimal ShippingPrice { get; set; }
    }
    public class ShippingResultDto
    {
        public string PaymentIntent { get; set; }
        public int DeliveryMethodName { get; set; }
        public decimal ShippingPrice { get; set; }
    }

}

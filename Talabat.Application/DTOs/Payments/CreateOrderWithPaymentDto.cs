using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.DTOs.Order;

namespace Talabat.Application.DTOs.Payments
{
    public class CreateOrderWithPaymentDto
    {
        public string BuyerEmail { get; set; }
        public ShippingAddressDto ShippingAddress { get; set; }
        public int DeliveryMethodId { get; set; }
        public int PaymentMethodId { get; set; }
        public List<OrderItemDto> OrderItems { get; set; }
    }
}

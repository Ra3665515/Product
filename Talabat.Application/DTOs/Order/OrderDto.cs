using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entities.Application.Orders;

namespace Talabat.Application.DTOs.Order
{
    public class OrderDto
    {
        public int Id { get; set; } 
        public string BuyerEmail { get; set; }
        public DateTimeOffset OrderDate { get; set; }
        public ShippingAddressDto ShippingAddress { get; set; }
        public string DeliveryMethod { get; set; }
        public decimal DeliveryPrice { get; set; }
        public List<OrderItemDto> OrderItems { get; set; }
        public decimal SubTotal { get; set; }
        public string Status { get; set; }
        public string PaymentMethod { get; set; }
        public int PaymentMethodId { get; set; }
        public string PaymentIntentId { get; set; }

        public decimal GetTotal() => SubTotal + DeliveryPrice;
    }
    public class CreateOrderDto
    {
        public string BasketId { get; set; }
        public int DeliveryMethodId { get; set; }
        public int PaymentMethodId { get; set; } 
        public ShippingAddressDto ShippingAddress { get; set; }
        public List<OrderItemDto> Items { get; set; }
    }

}

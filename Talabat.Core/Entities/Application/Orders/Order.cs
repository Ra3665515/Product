using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Talabat.Core.Entities.Application.Orders
{
    public class Order : BaseEntity<int>
    {
        public Order()
        {
        }

        public Order(string buyerEmail, ShippingAddress shippingAddress, DeliveryMethod deliveryMethod,
                    ICollection<OrderItem> orderItems, decimal subTotal, string paymentIntentId,
                    int paymentMethodId)
        {
            BuyerEmail = buyerEmail;
            ShippingAddress = shippingAddress;
            DeliveryMethod = deliveryMethod;
            OrderItems = orderItems;
            SubTotal = subTotal;
            PaymentIntentId = paymentIntentId;
            PaymentMethodId = paymentMethodId;
        }

        public string BuyerEmail { get; set; }
        public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.Now;
        public OrderStatus Status { get; set; } = OrderStatus.Pending;
        public ShippingAddress ShippingAddress { get; set; }

        public int? DeliveryMethodId { get; set; }
        public virtual DeliveryMethod DeliveryMethod { get; set; }

        public int? PaymentMethodId { get; set; }
        public virtual PaymentMethod PaymentMethod { get; set; }

        public decimal SubTotal { get; set; }
        public string PaymentIntentId { get; set; }

        public virtual ICollection<OrderItem> OrderItems { get; set; } = new HashSet<OrderItem>();
        public decimal GetTotal() => SubTotal + (DeliveryMethod?.Cost ?? 0);
    }
}

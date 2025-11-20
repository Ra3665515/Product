using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Talabat.Application.DTOs.Redis
{

    public class BasketDto
    {
        public string Id { get; set; }
        public List<BasketItemDto> Items { get; set; } = new List<BasketItemDto>();
        public decimal Total => Items.Sum(i => i.Price * i.Quantity);
        public int ItemCount => Items.Sum(i => i.Quantity);

        public string? PaymentMethod { get; set; }
        public string? DeliveryMethodName { get; set; }
        //public string ShippingDescription { get; set; } = "Free Shipping";
    }
    public class BasketItemDto
        {
            public int Id { get; set; }
            public string Name { get; set; }
            //public string PictureUrl { get; set; }
            public string Brand { get; set; }
            public string Type { get; set; }
            public decimal Price { get; set; }
            public int Quantity { get; set; }
        }

        public class CreateBasketDto
        {
            public string BasketId { get; set; }
            public List<BasketItemDto> Items { get; set; } = new List<BasketItemDto>();
        }

        public class UpdateBasketDto
        {
            public string Id { get; set; }
            public List<BasketItemDto> Items { get; set; } = new List<BasketItemDto>();
            public string? ClientSecret { get; set; }
            public string? PaymentIntent { get; set; }
            public int? DeliveryMethod { get; set; }
            public decimal ShippingPrice { get; set; }
        }

        public class AddItemToBasketDto
        {
            public int ProductId { get; set; }
            public string Name { get; set; }
            //public string PictureUrl { get; set; }
            public string Brand { get; set; }
            public string Type { get; set; }
            public decimal Price { get; set; }
            public int Quantity { get; set; } = 1;
        }

        public class BasketSummaryDto
        {
            public string BasketId { get; set; }
            public int TotalItems { get; set; }
            public decimal TotalAmount { get; set; }
            public decimal ShippingPrice { get; set; }
            public decimal GrandTotal => TotalAmount + ShippingPrice;
        }
}




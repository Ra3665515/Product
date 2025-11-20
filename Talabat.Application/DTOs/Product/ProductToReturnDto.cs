using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Talabat.Application.DTOs.Product
{
    public class ProductToReturnDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
         List<ProductImageDto> Images { get; set; }
        public string ProductBrand { get; set; }
        public string ProductType { get; set; }
    }
}

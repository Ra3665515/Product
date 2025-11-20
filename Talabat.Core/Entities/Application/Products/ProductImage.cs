using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Talabat.Core.Entities.Application.Products
{
    public class ProductImage : BaseEntity<int>
    {
        public string ImageUrl { get; set; }
        public string AltText { get; set; }
        public bool IsPrimary { get; set; } 

        public int ProductId { get; set; }
        public virtual Product Product { get; set; }
    }
}

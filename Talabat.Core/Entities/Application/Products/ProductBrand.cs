using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Talabat.Core.Entities.Application.Products
{
    public class ProductBrand : BaseEntity<int>
    {
        public string Name { get; set; }
        //Product ليه اكتر منProductBrand
        //(One-to-Many)
        //lazy loading=>virtual المنتجات بحملها لما تحتاجها
        public virtual ICollection<Product> Products { get; set; } = new HashSet<Product>();

    }
}

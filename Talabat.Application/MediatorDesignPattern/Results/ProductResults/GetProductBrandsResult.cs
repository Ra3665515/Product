using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.DTOs.Product;

namespace Talabat.Application.MediatorDesignPattern.Results.ProductResults
{
    public class GetProductBrandsResult
    {
        public List<ProductBrandDto> Brands { get; set; }
        public int Count { get; set; }
    }
}

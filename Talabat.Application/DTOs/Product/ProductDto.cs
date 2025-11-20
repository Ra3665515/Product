using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.Enums;

namespace Talabat.Application.DTOs.Product
{
    public class ProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public List<ProductImageDto> Images { get; set; } = new();
        //public ProductBrandDto ProductBrand { get; set; }
        //public ProductTypeDto ProductType { get; set; }
        public string ProductBrand { get; set; }
        public string ProductType { get; set; }
    }
    public class ProductDetailsDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }

        public ProductBrandDto ProductBrand { get; set; }
        public ProductTypeDto ProductType { get; set; }

        public List<ProductImageDto> Images { get; set; } = new();
    }

    public class CreateProductDto
    {
        public string Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public int ProductBrandId { get; set; }
        public int ProductTypeId { get; set; }
        public List<IFormFile> Images { get; set; } = new List<IFormFile>();
        public UploadMethod UploadMethod { get; set; } = UploadMethod.TaskWhenAll;
        public int ChunkSize { get; set; } = 5;

    }


}

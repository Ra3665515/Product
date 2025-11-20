using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.DTOs.Product;
using Talabat.Application.MediatorDesignPattern.Results.ProductResults;

namespace Talabat.Application.MediatorDesignPattern.Queries.ProductQueries
{
    public class GetProductQuery : IRequest<PaginatedResult<ProductDto>>
    {
        public string Sort { get; set; } = "name";
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 6;
        public int? BrandId { get; set; }
        public int? TypeId { get; set; }
        public string Search { get; set; } = "";
    }
}

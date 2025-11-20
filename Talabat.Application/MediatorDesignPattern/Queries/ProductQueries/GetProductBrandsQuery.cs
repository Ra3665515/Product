using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.MediatorDesignPattern.Results.ProductResults;

namespace Talabat.Application.MediatorDesignPattern.Queries.ProductQueries
{
    public class GetProductBrandsQuery : IRequest<GetProductBrandsResult>
    {
        public string SearchName { get; set; }

    }
}

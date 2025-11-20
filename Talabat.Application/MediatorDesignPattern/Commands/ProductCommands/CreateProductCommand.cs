using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.DTOs.Product;

namespace Talabat.Application.MediatorDesignPattern.Commands.ProductCommands
{
    public class CreateProductCommand : IRequest<ProductDto>
    {
        public CreateProductDto Product { get; set; }
        public string CreatedBy { get; set; }
    }
}

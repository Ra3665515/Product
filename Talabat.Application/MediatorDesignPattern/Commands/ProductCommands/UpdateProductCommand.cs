using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.DTOs.Product;

namespace Talabat.Application.MediatorDesignPattern.Commands.ProductCommands
{
    public class UpdateProductCommand : IRequest<bool>
    {
        public int ProductId { get; set; }
        public UpdateProductDto Product { get; set; } // 
    }
}

using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Talabat.Application.MediatorDesignPattern.Commands.RedisCommand
{
    public class DeleteBasketCommand : IRequest<bool>
    {
        public string BasketId { get; set; }

        public DeleteBasketCommand(string basketId)
        {
            BasketId = basketId;
        }
    }
}

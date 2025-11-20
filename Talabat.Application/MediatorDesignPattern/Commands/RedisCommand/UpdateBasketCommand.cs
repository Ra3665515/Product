using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.DTOs.Redis;

namespace Talabat.Application.MediatorDesignPattern.Commands.RedisCommand
{
   
    public class UpdateBasketCommand : IRequest<BasketDto>
    {
        public UpdateBasketDto Basket { get; set; }

        public UpdateBasketCommand(UpdateBasketDto basket)
        {
            Basket = basket;
        }
    }
}

using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.DTOs.Redis;

namespace Talabat.Application.MediatorDesignPattern.Commands.RedisCommand
{
    public class AddItemToBasketCommand : IRequest<BasketDto>
    {
        public string BasketId { get; set; }
        public AddItemToBasketDto Item { get; set; }

        public AddItemToBasketCommand(string basketId, AddItemToBasketDto item)
        {
            BasketId = basketId;
            Item = item;
        }
    }
}

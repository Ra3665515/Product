using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.DTOs.Redis;

namespace Talabat.Application.MediatorDesignPattern.Commands.RedisCommand
{
    public class RemoveItemFromBasketCommand : IRequest<BasketDto>
    {
        public string BasketId { get; set; }
        public int ItemId { get; set; }

        public RemoveItemFromBasketCommand(string basketId, int itemId)
        {
            BasketId = basketId;
            ItemId = itemId;
        }
    }
}

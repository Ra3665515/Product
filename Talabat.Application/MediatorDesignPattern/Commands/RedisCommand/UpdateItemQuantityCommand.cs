using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.DTOs.Redis;

namespace Talabat.Application.MediatorDesignPattern.Commands.RedisCommand
{
    public class UpdateItemQuantityCommand : IRequest<BasketDto>
    {
        public string BasketId { get; set; }
        public int ItemId { get; set; }
        public int Quantity { get; set; }

        public UpdateItemQuantityCommand(string basketId, int itemId, int quantity)
        {
            BasketId = basketId;
            ItemId = itemId;
            Quantity = quantity;
        }
    }
}

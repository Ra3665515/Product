using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.DTOs.Redis;

namespace Talabat.Application.MediatorDesignPattern.Commands.Redis
{
    public class CreateBasketCommand : IRequest<BasketDto>
    {
        public string BasketId { get; set; }
        public List<BasketItemDto> Items { get; set; }

        public CreateBasketCommand(string basketId, List<BasketItemDto> items)
        {
            BasketId = basketId;
            Items = items;
        }
    }
}

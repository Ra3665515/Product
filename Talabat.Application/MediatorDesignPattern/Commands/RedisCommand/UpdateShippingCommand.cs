using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.DTOs.Redis;

namespace Talabat.Application.MediatorDesignPattern.Commands.RedisCommand
{
    public class UpdateShippingCommand : IRequest<ShippingResultDto>
    {
        public string BasketId { get; }
        public UpdateShippingDto ShippingDto { get; }

        public UpdateShippingCommand(string basketId, UpdateShippingDto shippingDto)
        {
            BasketId = basketId;
            ShippingDto = shippingDto;
        }
    }

}

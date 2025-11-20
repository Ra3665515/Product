using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.DTOs.Redis;

namespace Talabat.Application.MediatorDesignPattern.Queries.RedisQueries
{
    public class GetBasketQuery : IRequest<BasketDto>
    {
        public string BasketId { get; set; }

        public GetBasketQuery(string basketId)
        {
            BasketId = basketId;
        }
    }
}

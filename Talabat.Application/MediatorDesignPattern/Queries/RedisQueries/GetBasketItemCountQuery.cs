using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Talabat.Application.MediatorDesignPattern.Queries.RedisQueries
{
    public class GetBasketItemCountQuery : IRequest<int>
    {
        public string BasketId { get; set; }

        public GetBasketItemCountQuery(string basketId)
        {
            BasketId = basketId;
        }
    }
}

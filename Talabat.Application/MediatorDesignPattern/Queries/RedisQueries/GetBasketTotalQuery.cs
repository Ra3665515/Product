using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Talabat.Application.MediatorDesignPattern.Queries.RedisQueries
{
    public class GetBasketTotalQuery : IRequest<decimal>
    {
        public string BasketId { get; set; }

        public GetBasketTotalQuery(string basketId)
        {
            BasketId = basketId;
        }
    }
}

using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Talabat.Application.MediatorDesignPattern.Queries.RedisQueries
{
    public class CheckBasketExistsQuery : IRequest<bool>
    {
        public string BasketId { get; set; }

        public CheckBasketExistsQuery(string basketId)
        {
            BasketId = basketId;
        }
    }
}

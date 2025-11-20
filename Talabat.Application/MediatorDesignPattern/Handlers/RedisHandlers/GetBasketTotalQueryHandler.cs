using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.MediatorDesignPattern.Queries.RedisQueries;
using Talabat.Core.Interfaces;

namespace Talabat.Application.MediatorDesignPattern.Handlers.RedisHandlers
{
    public class GetBasketTotalQueryHandler : IRequestHandler<GetBasketTotalQuery, decimal>
    {
        private readonly IBasketRepository _basketRepository;

        public GetBasketTotalQueryHandler(IBasketRepository basketRepository)
        {
            _basketRepository = basketRepository;
        }

        public async Task<decimal> Handle(GetBasketTotalQuery request, CancellationToken cancellationToken)
        {
            var basket = await _basketRepository.GetBasketAsync(request.BasketId);
            return basket?.Items.Sum(i => i.Price * i.Quantity) ?? 0;
        }
    }
}

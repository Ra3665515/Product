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
    public class GetBasketItemCountQueryHandler : IRequestHandler<GetBasketItemCountQuery, int>
    {
        private readonly IBasketRepository _basketRepository;

        public GetBasketItemCountQueryHandler(IBasketRepository basketRepository)
        {
            _basketRepository = basketRepository;
        }

        public async Task<int> Handle(GetBasketItemCountQuery request, CancellationToken cancellationToken)
        {
            var basket = await _basketRepository.GetBasketAsync(request.BasketId);
            return basket?.Items.Sum(i => i.Quantity) ?? 0;
        }
    }

}

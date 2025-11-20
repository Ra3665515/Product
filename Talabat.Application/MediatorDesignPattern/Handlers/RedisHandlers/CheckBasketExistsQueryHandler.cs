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
    public class CheckBasketExistsQueryHandler : IRequestHandler<CheckBasketExistsQuery, bool>
    {
        private readonly IBasketRepository _basketRepository;

        public CheckBasketExistsQueryHandler(IBasketRepository basketRepository)
        {
            _basketRepository = basketRepository;
        }

        public async Task<bool> Handle(CheckBasketExistsQuery request, CancellationToken cancellationToken)
        {
            var basket = await _basketRepository.GetBasketAsync(request.BasketId);
            return basket != null;
        }
    }
}

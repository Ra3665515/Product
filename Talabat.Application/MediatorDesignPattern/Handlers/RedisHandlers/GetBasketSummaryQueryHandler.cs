using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.DTOs.Redis;
using Talabat.Application.MediatorDesignPattern.Queries.RedisQueries;
using Talabat.Core.Interfaces;

namespace Talabat.Application.MediatorDesignPattern.Handlers.RedisHandlers
{
    public class GetBasketSummaryQueryHandler : IRequestHandler<GetBasketSummaryQuery, BasketSummaryDto>
    {
        private readonly IBasketRepository _basketRepository;

        public GetBasketSummaryQueryHandler(IBasketRepository basketRepository)
        {
            _basketRepository = basketRepository;
        }

        public async Task<BasketSummaryDto> Handle(GetBasketSummaryQuery request, CancellationToken cancellationToken)
        {
            var basket = await _basketRepository.GetBasketAsync(request.BasketId);

            if (basket == null)
            {
                return new BasketSummaryDto { BasketId = request.BasketId };
            }

            return new BasketSummaryDto
            {
                BasketId = basket.Id,
                TotalItems = basket.Items.Sum(i => i.Quantity),
                TotalAmount = basket.Items.Sum(i => i.Price * i.Quantity),
                ShippingPrice = basket.ShippingPrice
            };
        }
    }
}

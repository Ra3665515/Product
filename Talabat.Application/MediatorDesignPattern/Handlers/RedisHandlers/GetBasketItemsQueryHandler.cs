using AutoMapper;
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
    public class GetBasketItemsQueryHandler : IRequestHandler<GetBasketItemsQuery, List<BasketItemDto>>
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IMapper _mapper;

        public GetBasketItemsQueryHandler(IBasketRepository basketRepository, IMapper mapper)
        {
            _basketRepository = basketRepository;
            _mapper = mapper;
        }

        public async Task<List<BasketItemDto>> Handle(GetBasketItemsQuery request, CancellationToken cancellationToken)
        {
            var basket = await _basketRepository.GetBasketAsync(request.BasketId);
            return _mapper.Map<List<BasketItemDto>>(basket?.Items ?? new List<Core.Entities.Redis.BasketItem>());
        }
    }
}

using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.DTOs.Redis;
using Talabat.Application.MediatorDesignPattern.Commands.RedisCommand;
using Talabat.Core.Entities.Redis;
using Talabat.Core.Interfaces;

namespace Talabat.Application.MediatorDesignPattern.Handlers.RedisHandlers
{
    public class UpdateBasketCommandHandler : IRequestHandler<UpdateBasketCommand, BasketDto>
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IMapper _mapper;

        public UpdateBasketCommandHandler(IBasketRepository basketRepository, IMapper mapper)
        {
            _basketRepository = basketRepository;
            _mapper = mapper;
        }

        public async Task<BasketDto> Handle(UpdateBasketCommand request, CancellationToken cancellationToken)
        {
            var basket = _mapper.Map<CustomerBasket>(request.Basket);
            var result = await _basketRepository.UpdateBasketAsync(basket);
            return _mapper.Map<BasketDto>(result);
        }
    }

}

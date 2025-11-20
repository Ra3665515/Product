using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.DTOs.Redis;
using Talabat.Application.MediatorDesignPattern.Commands.RedisCommand;
using Talabat.Core.Interfaces;

namespace Talabat.Application.MediatorDesignPattern.Handlers.RedisHandlers
{
    public class RemoveItemFromBasketCommandHandler : IRequestHandler<RemoveItemFromBasketCommand, BasketDto>
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IMapper _mapper;

        public RemoveItemFromBasketCommandHandler(IBasketRepository basketRepository, IMapper mapper)
        {
            _basketRepository = basketRepository;
            _mapper = mapper;
        }

        public async Task<BasketDto> Handle(RemoveItemFromBasketCommand request, CancellationToken cancellationToken)
        {
            var basket = await _basketRepository.GetBasketAsync(request.BasketId);

            if (basket == null)
            {
                return new BasketDto { Id = request.BasketId };
            }

            var itemToRemove = basket.Items.FirstOrDefault(i => i.Id == request.ItemId);
            if (itemToRemove != null)
            {
                basket.Items.Remove(itemToRemove);
            }

            var result = await _basketRepository.UpdateBasketAsync(basket);
            return _mapper.Map<BasketDto>(result);
        }
    }

}

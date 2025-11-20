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

    public class UpdateItemQuantityCommandHandler : IRequestHandler<UpdateItemQuantityCommand, BasketDto>
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IMapper _mapper;

        public UpdateItemQuantityCommandHandler(IBasketRepository basketRepository, IMapper mapper)
        {
            _basketRepository = basketRepository;
            _mapper = mapper;
        }

        public async Task<BasketDto> Handle(UpdateItemQuantityCommand request, CancellationToken cancellationToken)
        {
            var basket = await _basketRepository.GetBasketAsync(request.BasketId);

            if (basket == null)
            {
                return new BasketDto { Id = request.BasketId };
            }

            var itemToUpdate = basket.Items.FirstOrDefault(i => i.Id == request.ItemId);
            if (itemToUpdate != null)
            {
                if (request.Quantity <= 0)
                {
                    basket.Items.Remove(itemToUpdate);
                }
                else
                {
                    itemToUpdate.Quantity = request.Quantity;
                }
            }

            var result = await _basketRepository.UpdateBasketAsync(basket);
            return _mapper.Map<BasketDto>(result);
        }
    }
}

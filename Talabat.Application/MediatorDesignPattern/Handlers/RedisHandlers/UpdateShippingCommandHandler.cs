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
    public class UpdateShippingCommandHandler
    : IRequestHandler<UpdateShippingCommand, ShippingResultDto>
    {
        private readonly IBasketRepository _basketRepository;

        public UpdateShippingCommandHandler(IBasketRepository basketRepository)
        {
            _basketRepository = basketRepository;
        }

        public async Task<ShippingResultDto> Handle(UpdateShippingCommand request, CancellationToken cancellationToken)
        {
            var basket = await _basketRepository.GetBasketAsync(request.BasketId);

            if (basket == null)
                throw new KeyNotFoundException("Basket not found.");

            basket.PaymentIntentId = request.ShippingDto.PaymentIntent;
            basket.DeliveryMethodId = request.ShippingDto.DeliveryMethodName;
            basket.ShippingPrice = request.ShippingDto.ShippingPrice;

            await _basketRepository.UpdateBasketAsync(basket);

            return new ShippingResultDto
            {
                PaymentIntent = basket.PaymentIntentId,
                DeliveryMethodName = basket.DeliveryMethodId ?? 0,
                ShippingPrice = basket.ShippingPrice
            };
        }
    }

}

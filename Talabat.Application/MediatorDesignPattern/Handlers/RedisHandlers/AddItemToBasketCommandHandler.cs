using AutoMapper;
using MediatR;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Talabat.Application.DTOs.Redis;
using Talabat.Application.MediatorDesignPattern.Commands.RedisCommand;
using Talabat.Core.Entities.Application.Products;
using Talabat.Core.Entities.Redis;
using Talabat.Core.Interfaces;

namespace Talabat.Application.MediatorDesignPattern.Handlers.RedisHandlers
{
    public class AddItemToBasketCommandHandler : IRequestHandler<AddItemToBasketCommand, BasketDto>
    {
        private readonly IBasketRepository _basketRepository;
        private readonly IGenericRepository<Product> _productRepository;
        private readonly IMapper _mapper;

        public AddItemToBasketCommandHandler(
            IBasketRepository basketRepository,
            IGenericRepository<Product> productRepository,
            IMapper mapper)
        {
            _basketRepository = basketRepository;
            _productRepository = productRepository;
            _mapper = mapper;
        }

        public async Task<BasketDto> Handle(AddItemToBasketCommand request, CancellationToken cancellationToken)
        {
            var product = await _productRepository.GetByIdAsync(request.Item.ProductId);
            if (product == null)
                throw new KeyNotFoundException($"Product with ID {request.Item.ProductId} does not exist.");

            // في حالة إضافة  Stock 
            // if (product.Stock < request.Item.Quantity)
            //     throw new InvalidOperationException($"Product '{product.Name}' is out of stock or not enough quantity available.");

            var basket = await _basketRepository.GetBasketAsync(request.BasketId) ?? new CustomerBasket { Id = request.BasketId };

            var existingItem = basket.Items.FirstOrDefault(i => i.Id == product.Id);
            if (existingItem != null)
            {
                existingItem.Quantity += request.Item.Quantity;

                  }
            else
            {
                var newItem = new BasketItem
                {
                    Id = product.Id,
                    Name = product.Name,
                    Brand = product.ProductBrand?.Name,
                    Type = product.ProductType?.Name,
                    Price = product.Price,
                    Quantity = request.Item.Quantity
                };
                basket.Items.Add(newItem);
            }

            var result = await _basketRepository.UpdateBasketAsync(basket);

            return _mapper.Map<BasketDto>(result);
        }
    }
}

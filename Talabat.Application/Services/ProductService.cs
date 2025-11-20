using AutoMapper;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.DTOs.Product;
using Talabat.Application.Interfaces;
using Talabat.Application.Notifications.Events;
using Talabat.Application.Notifications.Interfaces;
using Talabat.Core.Entities.Application.Products;
using Talabat.Core.Interfaces;

namespace Talabat.Application.Services
{
    public class ProductService : IProductService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMapper _mapper;
        private readonly IProductNotifier _productNotifier;
        private readonly ILogger<ProductService> _logger;

        public ProductService(
            IUnitOfWork unitOfWork,
            IMapper mapper,
            IProductNotifier productNotifier,
            ILogger<ProductService> logger)
        {
            _unitOfWork = unitOfWork;
            _mapper = mapper;
            _productNotifier = productNotifier;
            _logger = logger;
        }

        public async Task<ProductDto> CreateProductAsync(CreateProductDto createProductDto, string createdBy)
        {
            try
            {
                await _unitOfWork.BeginTransactionAsync();

                var product = _mapper.Map<Product>(createProductDto);

                var createdProduct = await _unitOfWork.Repository<Product>().AddAsync(product);
                await _unitOfWork.Complete(); 

                await _unitOfWork.CommitTransactionAsync();

                var productDto = _mapper.Map<ProductDto>(createdProduct);

                var productEvent = new ProductCreatedEvent
                {
                    ProductId = createdProduct.Id,
                    ProductName = createdProduct.Name,
                    Price = createdProduct.Price,
                    CreatedBy = createdBy,
                    CreatedAt = DateTime.UtcNow
                };

                _ = Task.Run(async () =>
                {
                    try
                    {
                        await _productNotifier.NotifyAllAsync(productEvent);
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Error in product notification");
                    }
                });

                return productDto;
            }
            catch (Exception)
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }
        }
    }
}

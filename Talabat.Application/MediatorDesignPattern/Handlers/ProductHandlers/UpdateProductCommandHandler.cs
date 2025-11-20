using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.MediatorDesignPattern.Commands.ProductCommands;
using Talabat.Core.Entities.Application.Products;
using Talabat.Core.Interfaces;

namespace Talabat.Application.MediatorDesignPattern.Handlers.ProductHandlers
{
    public class UpdateProductCommandHandler : IRequestHandler<UpdateProductCommand, bool>
    {
        private readonly IGenericRepository<Product> _productRepo;
        private readonly IGenericRepository<ProductBrand> _brandRepo;
        private readonly IGenericRepository<ProductType> _typeRepo;
        private readonly IMapper _mapper;

        public UpdateProductCommandHandler(
            IGenericRepository<Product> productRepo,
            IGenericRepository<ProductBrand> brandRepo,
            IGenericRepository<ProductType> typeRepo,
            IMapper mapper)
        {
            _productRepo = productRepo;
            _brandRepo = brandRepo;
            _typeRepo = typeRepo;
            _mapper = mapper;
        }

        public async Task<bool> Handle(UpdateProductCommand request, CancellationToken cancellationToken)
        {
            var existingProduct = await _productRepo.GetByIdAsync(request.ProductId);
            if (existingProduct == null) return false;

            existingProduct.Name = request.Product.Name;
            existingProduct.Description = request.Product.Description;
            existingProduct.Price = request.Product.Price;

            if (!string.IsNullOrEmpty(request.Product.ProductBrand))
            {
                var allBrands = await _brandRepo.GetAllAsync();
                var brand = allBrands.FirstOrDefault(b => b.Name.ToLower() == request.Product.ProductBrand.ToLower());
                if (brand != null)
                    existingProduct.ProductBrandId = brand.Id;
            }

            if (!string.IsNullOrEmpty(request.Product.ProductType))
            {
                var allTypes = await _typeRepo.GetAllAsync();
                var type = allTypes.FirstOrDefault(t => t.Name.ToLower() == request.Product.ProductType.ToLower());
                if (type != null)
                    existingProduct.ProductTypeId = type.Id;
            }

            if (request.Product.Images != null && request.Product.Images.Any())
            {
                existingProduct.Images = request.Product.Images.Select(img => new ProductImage
                {
                    Id = img.Id,
                    ImageUrl = img.ImageUrl,
                    AltText = img.AltText,
                    IsPrimary = img.IsPrimary,
                    ProductId = request.ProductId
                }).ToList();
            }

            await _productRepo.UpdateAsync(existingProduct);
            return true;
        }
    }
}

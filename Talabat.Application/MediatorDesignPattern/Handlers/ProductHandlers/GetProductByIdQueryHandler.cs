using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.DTOs.Product;
using Talabat.Application.MediatorDesignPattern.Queries.ProductQueries;
using Talabat.Core.Entities.Application.Products;
using Talabat.Core.Interfaces;
using Talabat.Core.Specifications;
using Talabat.Core.Specifications.ProductSpecification;

namespace Talabat.Application.MediatorDesignPattern.Handlers.ProductHandlers
{
    public class GetProductByIdQueryHandler : IRequestHandler<GetProductByIdQuery, ProductDto>
    {
        private readonly IGenericRepository<Product> _productRepo;
        private readonly IMapper _mapper;

        public GetProductByIdQueryHandler(IGenericRepository<Product> productRepo, IMapper mapper)
        {
            _productRepo = productRepo;
            _mapper = mapper;
        }

        public async Task<ProductDto> Handle(GetProductByIdQuery request, CancellationToken cancellationToken)
        {
            var spec = new ProductWithBrandAndTypeSpecification(request.ProductId);
            var product = await _productRepo.GetByIdWithSpecAsync(spec);

            if (product == null)
                return null;

            return _mapper.Map<ProductDto>(product);
        }
    }
}

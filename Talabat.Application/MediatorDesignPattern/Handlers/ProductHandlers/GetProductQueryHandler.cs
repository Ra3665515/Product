using AutoMapper;
using MediatR;
using Talabat.Application.DTOs.Product;
using Talabat.Application.MediatorDesignPattern.Queries.ProductQueries;
using Talabat.Core.Entities.Application.Products;
using Talabat.Core.Interfaces;
using Talabat.Core.Specifications.ProductSpecification;

public class GetProductQueryHandler : IRequestHandler<GetProductQuery, PaginatedResult<ProductDto>>
{
    private readonly IGenericRepository<Product> _productRepo;
    private readonly IMapper _mapper;

    public GetProductQueryHandler(IGenericRepository<Product> productRepo, IMapper mapper)
    {
        _productRepo = productRepo;
        _mapper = mapper;
    }

    public async Task<PaginatedResult<ProductDto>> Handle(GetProductQuery request, CancellationToken cancellationToken)
    {
        var specParams = new ProductSpecParams
        {
            Sort = request.Sort,
            PageIndex = request.PageIndex,
            PageSize = request.PageSize,
            BrandId = request.BrandId,
            TypeId = request.TypeId,
            Search = request.Search,
            IsPaginationEnable = true
        };

        var spec = new ProductWithBrandAndTypeSpecification(specParams);

        var products = await _productRepo.GetAllWithSpecAsync(spec);
        var totalItems = await _productRepo.GetCountWithSpecAsync(spec);

        var data = _mapper.Map<IReadOnlyList<ProductDto>>(products);

        return new PaginatedResult<ProductDto>(data, totalItems, request.PageIndex, request.PageSize);
    }
}
using MediatR;
using AutoMapper;
using Talabat.Core.Interfaces;
using Talabat.Core.Specifications.OrderSpecifications;
using Talabat.Application.MediatorDesignPattern.Queries.OrderQueries;
using Talabat.Application.DTOs.Order;
using Order = Talabat.Core.Entities.Application.Orders.Order;

namespace Talabat.Application.MediatorDesignPattern.Handlers.OrderHandlers
{
    public class GetOrderByIdQueryHandler
        : IRequestHandler<GetOrderByIdQuery, OrderDto>
    {
        private readonly IGenericRepository<Order> _orderRepo;
        private readonly IMapper _mapper;

        public GetOrderByIdQueryHandler(IGenericRepository<Order> orderRepo, IMapper mapper)
        {
            _orderRepo = orderRepo;
            _mapper = mapper;
        }

        public async Task<OrderDto> Handle(GetOrderByIdQuery request, CancellationToken cancellationToken)
        {
            var spec = new OrderWithItemsAndDeliveryMethodSpecification(request.OrderId, request.BuyerEmail);
            var order = await _orderRepo.GetByIdWithSpecAsync(spec);
            return _mapper.Map<OrderDto>(order);
        }
    }
}
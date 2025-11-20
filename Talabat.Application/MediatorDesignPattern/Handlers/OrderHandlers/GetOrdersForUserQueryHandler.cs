using MediatR;
using AutoMapper;
using Talabat.Core.Interfaces;
using Talabat.Core.Specifications.OrderSpecifications;
using Talabat.Application.MediatorDesignPattern.Queries.OrderQueries;
using Talabat.Application.DTOs.Order;
using Order = Talabat.Core.Entities.Application.Orders.Order;

namespace Talabat.Application.MediatorDesignPattern.Handlers.OrderHandlers
{
   

    public class GetOrdersForUserQueryHandler
        : IRequestHandler<GetOrdersForUserQuery, List<OrderToReturnDto>> 
    {
        private readonly IGenericRepository<Order> _orderRepo;
        private readonly IMapper _mapper;

        public GetOrdersForUserQueryHandler(IGenericRepository<Order> orderRepo, IMapper mapper)
        {
            _orderRepo = orderRepo;
            _mapper = mapper;
        }

        public async Task<List<OrderToReturnDto>> Handle(GetOrdersForUserQuery request, CancellationToken cancellationToken)
        {
            var spec = new OrderWithItemsAndDeliveryMethodSpecification(request.BuyerEmail);
            var orders = await _orderRepo.GetAllWithSpecAsync(spec);
            return _mapper.Map<List<OrderToReturnDto>>(orders);
        }
    }
}
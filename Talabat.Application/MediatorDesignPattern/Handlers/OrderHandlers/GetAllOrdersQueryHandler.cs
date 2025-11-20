using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.DTOs.Order;
using Talabat.Application.MediatorDesignPattern.Queries.OrderQueries;
using Talabat.Core.Entities.Application.Orders;
using Talabat.Core.Interfaces;
using Talabat.Core.Specifications.OrderSpecifications;

namespace Talabat.Application.MediatorDesignPattern.Handlers.OrderHandlers
{
    public class GetAllOrdersQueryHandler
           : IRequestHandler<GetAllOrdersQuery, IReadOnlyList<OrderToReturnDto>>
    {
        private readonly IGenericRepository<Order> _orderRepo;
        private readonly IMapper _mapper;

        public GetAllOrdersQueryHandler(
            IGenericRepository<Order> orderRepo,
            IMapper mapper)
        {
            _orderRepo = orderRepo;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<OrderToReturnDto>> Handle(
            GetAllOrdersQuery request,
            CancellationToken cancellationToken)
        {
            var spec = new OrderWithItemsAndDeliveryMethodSpecification();
            var orders = await _orderRepo.GetAllWithSpecAsync(spec);

            return _mapper.Map<IReadOnlyList<OrderToReturnDto>>(orders);
        }
    }
}

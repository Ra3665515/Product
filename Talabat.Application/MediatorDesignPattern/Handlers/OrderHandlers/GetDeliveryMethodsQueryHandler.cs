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

namespace Talabat.Application.MediatorDesignPattern.Handlers.OrderHandlers
{
    public class GetDeliveryMethodsQueryHandler : IRequestHandler<GetDeliveryMethodsQuery, List<DeliveryMethodDto>>
    {
        private readonly IGenericRepository<DeliveryMethod> _deliveryMethodRepo;
        private readonly IMapper _mapper;

        public GetDeliveryMethodsQueryHandler(IGenericRepository<DeliveryMethod> deliveryMethodRepo, IMapper mapper)
        {
            _deliveryMethodRepo = deliveryMethodRepo;
            _mapper = mapper;
        }

        public async Task<List<DeliveryMethodDto>> Handle(GetDeliveryMethodsQuery request, CancellationToken cancellationToken)
        {
            var deliveryMethods = await _deliveryMethodRepo.GetAllAsync();
            return _mapper.Map<List<DeliveryMethodDto>>(deliveryMethods);
        }
    }
}
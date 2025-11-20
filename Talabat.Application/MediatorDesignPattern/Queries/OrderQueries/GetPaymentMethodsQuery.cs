using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.DTOs.Payments;
using Talabat.Core.Entities.Application.Orders;
using Talabat.Core.Interfaces;

namespace Talabat.Application.MediatorDesignPattern.Queries.OrderQueries
{
    public class GetPaymentMethodsQuery : IRequest<IReadOnlyList<PaymentMethodDto>>
    {
    }

    public class GetPaymentMethodsQueryHandler : IRequestHandler<GetPaymentMethodsQuery, IReadOnlyList<PaymentMethodDto>>
    {
        private readonly IGenericRepository<PaymentMethod> _paymentMethodRepo;
        private readonly IMapper _mapper;

        public GetPaymentMethodsQueryHandler(IGenericRepository<PaymentMethod> paymentMethodRepo, IMapper mapper)
        {
            _paymentMethodRepo = paymentMethodRepo;
            _mapper = mapper;
        }

        public async Task<IReadOnlyList<PaymentMethodDto>> Handle(GetPaymentMethodsQuery request, CancellationToken cancellationToken)
        {
            var paymentMethods = await _paymentMethodRepo.GetAllAsync();
            var activeMethods = paymentMethods.Where(p => p.IsActive).ToList();
            return _mapper.Map<IReadOnlyList<PaymentMethodDto>>(activeMethods);
        }
    }
}

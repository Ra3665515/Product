using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.MediatorDesignPattern.Queries.OrderQueries;
using Talabat.Core.Entities.Application.Orders;
using Talabat.Core.Interfaces;

namespace Talabat.Application.MediatorDesignPattern.Handlers.OrderHandlers
{
    public class GetPaymentMethodByIdQueryHandler : IRequestHandler<GetPaymentMethodByIdQuery, PaymentMethod>
    {
        private readonly IGenericRepository<PaymentMethod> _paymentMethodRepo;

        public GetPaymentMethodByIdQueryHandler(IGenericRepository<PaymentMethod> paymentMethodRepo)
        {
            _paymentMethodRepo = paymentMethodRepo;
        }

        public async Task<PaymentMethod> Handle(GetPaymentMethodByIdQuery request, CancellationToken cancellationToken)
        {
            return await _paymentMethodRepo.GetByIdAsync(request.Id);
        }
    }

}

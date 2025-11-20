using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.DTOs.Order;

namespace Talabat.Application.MediatorDesignPattern.Queries.OrderQueries
{
    public class GetDeliveryMethodsQuery : IRequest<List<DeliveryMethodDto>>
    {
    }
}

using AutoMapper;
using MediatR;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Application.DTOs.Order;
using Talabat.Core.Entities.Application.Orders;
using Talabat.Core.Interfaces;

namespace Talabat.Application.MediatorDesignPattern.Queries.OrderQueries
{
    public class GetPaymentMethodByIdQuery : IRequest<PaymentMethod>
    {
        public int Id { get; set; }
    }


  

}

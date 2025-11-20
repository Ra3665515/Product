using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entities.Application.Orders;

namespace Talabat.Core.Specifications.OrderSpecifications
{
    public class OrderSpecParams
    {
        private const int MaxPageSize = 50;
        private int _pageSize = 6;

        public int PageIndex { get; set; } = 1;
        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = (value > MaxPageSize) ? MaxPageSize : value;
        }

        public string Sort { get; set; }
        public string SearchEmail { get; set; }
        public OrderStatus? Status { get; set; }
        public DateTimeOffset? FromDate { get; set; }
        public DateTimeOffset? ToDate { get; set; }

        public bool IsPaginationEnabled { get; set; } = true;
    }
}

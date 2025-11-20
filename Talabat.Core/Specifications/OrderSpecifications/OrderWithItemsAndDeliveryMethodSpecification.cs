using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entities.Application.Orders;
using Talabat.Core.Specifications.Talabat.Core.Specifications;

namespace Talabat.Core.Specifications.OrderSpecifications
{
    public class OrderWithItemsAndDeliveryMethodSpecification : BaseSpecification<Order>
    {
        public OrderWithItemsAndDeliveryMethodSpecification()
            : base()
        {
            AddInclude(o => o.OrderItems);
            AddInclude(o => o.DeliveryMethod);
            AddOrderByDescending(o => o.OrderDate);
        }

        // Constructor للـ User
        public OrderWithItemsAndDeliveryMethodSpecification(string buyerEmail)
           : base(o => o.BuyerEmail == buyerEmail)
        {
            AddInclude(o => o.OrderItems);
            AddInclude(o => o.DeliveryMethod);
            AddOrderByDescending(o => o.OrderDate);
        }

        public OrderWithItemsAndDeliveryMethodSpecification(int orderId, string buyerEmail)
            : base(o => o.Id == orderId && o.BuyerEmail == buyerEmail)
        {
            AddInclude(o => o.OrderItems);
            AddInclude(o => o.DeliveryMethod);
        }

        public OrderWithItemsAndDeliveryMethodSpecification(OrderSpecParams specParams)
            : base(o =>
                (string.IsNullOrEmpty(specParams.SearchEmail) || o.BuyerEmail.ToLower().Contains(specParams.SearchEmail)) &&
                (!specParams.Status.HasValue || o.Status == specParams.Status.Value) &&
                (!specParams.FromDate.HasValue || o.OrderDate >= specParams.FromDate.Value) &&
                (!specParams.ToDate.HasValue || o.OrderDate <= specParams.ToDate.Value)
            )
        {
            AddInclude(o => o.OrderItems);
            AddInclude(o => o.DeliveryMethod);

            ApplySorting(specParams.Sort);
            ApplyPagination(specParams);
        }

        private void ApplySorting(string sort)
        {
            switch (sort?.ToLower())
            {
                case "dateasc":
                    AddOrderBy(o => o.OrderDate);
                    break;
                case "totalasc":
                    AddOrderBy(o => o.GetTotal());
                    break;
                case "totaldesc":
                    AddOrderByDescending(o => o.GetTotal());
                    break;
                case "emailasc":
                    AddOrderBy(o => o.BuyerEmail);
                    break;
                case "emaildesc":
                    AddOrderByDescending(o => o.BuyerEmail);
                    break;
                case "statusasc":
                    AddOrderBy(o => o.Status);
                    break;
                case "statusdesc":
                    AddOrderByDescending(o => o.Status);
                    break;
                case "date":
                case "datedesc":
                default:
                    AddOrderByDescending(o => o.OrderDate);
                    break;
            }
        }

        private void ApplyPagination(OrderSpecParams specParams)
        {
            if (specParams.IsPaginationEnabled)
            {
                var pageSize = specParams.PageSize > 0 ? specParams.PageSize : 6;
                var pageIndex = specParams.PageIndex > 0 ? specParams.PageIndex : 1;
                var skip = pageSize * (pageIndex - 1);
                ApplyPaging(skip, pageSize); 
            }
        }
    }
}


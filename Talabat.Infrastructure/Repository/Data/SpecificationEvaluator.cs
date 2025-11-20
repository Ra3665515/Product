using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entities;
using Talabat.Core.Specifications;

namespace Talabat.Infrastructure.Repository.Data
{
    public class SpecificationEvaluator<T> where T : BaseEntity<int>
    {
        public static IQueryable<T> GetQuery(IQueryable<T> inputQuery, ISpecification<T> specification, bool applyPaging = true)
        {
            var query = inputQuery;

            // WHERE 
            if (specification.Criteria != null)
            {
                query = query.Where(specification.Criteria);
            }

            // INCLUDES Eager Loading
            if (specification.Includes != null && specification.Includes.Any())
            {
                query = specification.Includes.Aggregate(query,
                    (current, include) => current.Include(include));
            }

            // ORDER BY Ascending
            if (specification.OrderBy != null)
            {
                query = query.OrderBy(specification.OrderBy);
            }

            // ORDER BY Descending
            if (specification.OrderByDescending != null)
            {
                query = query.OrderByDescending(specification.OrderByDescending);
            }

            //  PAGINATION
            if (specification.IsPagingEnabled && applyPaging) // IsPagingEnabled بدل IsPaginationEnable
            {
                query = query.Skip(specification.Skip).Take(specification.Take);
            }

            return query;
        }
    }
}

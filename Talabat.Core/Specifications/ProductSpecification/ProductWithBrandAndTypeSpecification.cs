using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Talabat.Core.Entities.Application.Products;
using Talabat.Core.Specifications.Talabat.Core.Specifications;

namespace Talabat.Core.Specifications.ProductSpecification
{
    public class ProductWithBrandAndTypeSpecification : BaseSpecification<Product>
    {
        public ProductWithBrandAndTypeSpecification()
           : base()
        {
            AddInclude(p => p.ProductBrand);
            AddInclude(p => p.ProductType);
            AddInclude(x => x.Images);
            AddOrderBy(p => p.Name);
        }

        public ProductWithBrandAndTypeSpecification(ProductSpecParams specParams)
            : base(p =>
                (string.IsNullOrEmpty(specParams.Search) || p.Name.ToLower().Contains(specParams.Search)) &&
                (!specParams.BrandId.HasValue || p.ProductBrandId == specParams.BrandId) &&
                (!specParams.TypeId.HasValue || p.ProductTypeId == specParams.TypeId)
            )
        {
            AddInclude(p => p.ProductBrand);
            AddInclude(p => p.ProductType);
            AddInclude(x => x.Images);

            ApplySorting(specParams.Sort);
            ApplyPagination(specParams);
        }

        public ProductWithBrandAndTypeSpecification(int id)
            : base(p => p.Id == id)
        {
            AddInclude(p => p.ProductBrand);
            AddInclude(p => p.ProductType);
            AddInclude(x => x.Images);
        }

        private void ApplySorting(string sort)
        {
            switch (sort?.ToLower())
            {
                case "priceasc":
                    AddOrderBy(p => p.Price);
                    break;
                case "pricedesc":
                    AddOrderByDescending(p => p.Price);
                    break;
                case "namedesc":
                    AddOrderByDescending(p => p.Name);
                    break;
                case "name":
                case "nameasc":
                default:
                    AddOrderBy(p => p.Name);
                    break;
            }
        }

        private void ApplyPagination(ProductSpecParams specParams)
        {
            if (specParams.IsPaginationEnable)
            {
                var pageSize = specParams.PageSize > 0 ? specParams.PageSize : 6;
                var pageIndex = specParams.PageIndex > 0 ? specParams.PageIndex : 1;
                ApplyPaging(pageSize * (pageIndex - 1), pageSize);
            }
        }
    }
}

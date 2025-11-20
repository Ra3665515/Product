using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Talabat.Core.Specifications.ProductSpecification
{
    public class ProductSpecParams
    {
        private const int MaxPageSize = 50;
        public int PageIndex { get; set; } = 1;

        private int _pageSize = 6;
        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = value > MaxPageSize ? MaxPageSize : value;
        }

        public int? BrandId { get; set; }
        public int? TypeId { get; set; }

        private string _sort = "name";
        public string Sort
        {
            get => _sort;
            set => _sort = string.IsNullOrEmpty(value) ? "name" : value;
        }

        private string _search = "";
        public string Search
        {
            get => _search;
            set => _search = string.IsNullOrEmpty(value) ? "" : value.ToLower();
        }

        public bool IsPaginationEnable { get; set; } = true;
    }
}

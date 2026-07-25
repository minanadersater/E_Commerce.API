using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Params
{
    public class ProductQueryParams
    {
        public int? BrandId { get; set; }
        public int? typeId { get; set; }
        public string? SearchValue { get; set; }

        public ProductSortingOptions sort { get; set; }

        private int pageIndex = 1;
        public int PageIndex
        {
            get => pageIndex;
            set => pageIndex = value < 1 ? 1 : value;   // ✅ منع القيم الصفرية أو السالبة
        }

        private const int DefaultPageSize = 5;
        private const int MaxPageSize = 10;
        private int pageSize = DefaultPageSize;
        public int PageSize
        {
            get => pageSize;
            set => pageSize = value > MaxPageSize ? MaxPageSize : (value < DefaultPageSize ? DefaultPageSize : value);
        }
    }
}
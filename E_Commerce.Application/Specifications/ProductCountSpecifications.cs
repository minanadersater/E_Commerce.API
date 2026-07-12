using E_Commerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Specifications
{
    public class ProductCountSpecifications : BaseSpecifications<Product, int>

    {
        public ProductCountSpecifications(int? brandId, int? typeId, string? searchValue)
            : base(p =>
                    (!brandId.HasValue || p.BrandId == brandId)
                     && (!typeId.HasValue || p.TypeId == typeId)
                     && (string.IsNullOrEmpty(searchValue)
                     || p.Name.ToLower().Contains(searchValue.ToLower()))
        )
        {

        }
    }
}

using E_Commerce.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Specifications
{
    public class ProductSpecifications : BaseSpecifications<Product, int>
    {
        public ProductSpecifications(int? brandId, int? typeId)
            :base(P=> (!brandId.HasValue || P.BrandId == brandId) 
            && (typeId.HasValue || P.TypeId == typeId))
        {
            AddInclude(p => p.Brand);
            AddInclude(p => p.Type);
        }

        public ProductSpecifications(int id) : base(p => p.Id == id) 
        {
            AddInclude(p => p.Brand);
            AddInclude(p => p.Type);
        }
    }
}

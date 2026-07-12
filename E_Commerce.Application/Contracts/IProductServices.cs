using E_Commerce.Application.Common;
using E_Commerce.Application.DTO.Products;
using E_Commerce.Application.DTO_s.Products;
using E_Commerce.Application.Params;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Contracts
{
    public interface IProductServices
    {
        Task<Result<PaginatedResult<ProductDto>>>GetAllProductsAsync(ProductQueryParams queryParams, CancellationToken ct=default);
        Task<Result<IReadOnlyList<BrandDto>>>GetAllProductBransAsync(CancellationToken ct=default);
        Task<Result<IReadOnlyList<TypeDto>>>GetAllProductTypesAsync( CancellationToken ct=default);

      //  Task<Result<IReadOnlyList<ProductDto>>> GetByIdAsync(int id, CancellationToken ct=default);
        Task<Result<ProductDto>> GetByIdAsync(int id, CancellationToken ct = default);
    }
}

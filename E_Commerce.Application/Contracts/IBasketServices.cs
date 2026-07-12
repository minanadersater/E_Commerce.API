using E_Commerce.Application.Common;
using E_Commerce.Application.DTO_s.Baskets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Contracts
{
    public interface IBasketServices
    {
        Task<Result<BasketDto>> GetBasketAsync(string buyerId,CancellationToken ct=default);
        Task<Result<BasketDto>> CreateOrUpdateBasketAsync(BasketDto basket,CancellationToken ct=default);
        Task<Result<bool>> DeleteBasketAsync(string id,CancellationToken ct=default);
    }
}

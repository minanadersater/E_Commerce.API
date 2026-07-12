using E_Commerce.Domain.Entities.Baskets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Domain.Contracts
{
    public interface IBasketRepository
    {
        Task <CustomerBasket> GetBasketAsync (String basketId,CancellationToken Ct =default);
        Task <CustomerBasket> CreateOrUpdateBasketAsync (CustomerBasket basket,TimeSpan? timeToLive =null,CancellationToken Ct =default);
        Task<bool> DeleteBasketAsync (string id,CancellationToken Ct =default);
    }
}

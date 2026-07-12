using AutoMapper;
using E_Commerce.Application.Common;
using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTO_s.Baskets;
using E_Commerce.Domain.Contracts;
using E_Commerce.Domain.Entities.Baskets;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace E_Commerce.Application.Services
{
    public class BasketServices : IBasketServices
    {
        private readonly IBasketRepository basketRepository;
        private readonly IMapper mapper;

        public BasketServices(IBasketRepository basketRepository,IMapper mapper)
        {
            this.basketRepository = basketRepository;
            this.mapper = mapper;
        }
        public async Task<Result<BasketDto>> CreateOrUpdateBasketAsync(BasketDto basket, CancellationToken ct = default)
        {
            var CustomerBasket = mapper.Map<CustomerBasket>(basket);
            var Result =await basketRepository.CreateOrUpdateBasketAsync(CustomerBasket,TimeSpan.FromDays(1), ct);
            return Result is not null ?Result<BasketDto>.ok(mapper.Map<BasketDto>(Result)) : Result<BasketDto>.Fail(Error.Failuer("CreateOrUpdateBasket.Failuer","Can not Set This Basket") );
        }

        public async Task<Result<bool>> DeleteBasketAsync(string id, CancellationToken ct = default)
        {
            var Result = await basketRepository.DeleteBasketAsync(id, ct);
            return Result ? Result<bool>.ok(true) : Result<bool>.Fail(Error.Failuer("DeleteBasket.Failuer","Can not Delete This Basket"));
        }

        public async Task<Result<BasketDto>> GetBasketAsync(string buyerId, CancellationToken ct = default)
        {
           var Result =await basketRepository.GetBasketAsync(buyerId, ct);
            if (Result is null)
            return Result<BasketDto>.Fail(Error.NotFound ("GetBasket.Failuer", "Can not Get This Basket"));
            return Result<BasketDto>.ok(mapper.Map<BasketDto>(Result));
        }
    }
}

using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTO_s.Baskets;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{

    public class BasketController : ApiBaseController
    {
        private readonly IBasketServices basketServices;

        public BasketController(IBasketServices basketServices)
        {
            this.basketServices = basketServices;
        }
        [HttpGet("{id}")]
        public async Task<ActionResult<BasketDto>> GetBasket(String id, CancellationToken ct)
        {
            var basket = await basketServices.GetBasketAsync(id, ct);
            return ToActionResult(basket);
        }

        [HttpPost]
        public async Task<ActionResult<BasketDto>> CreaeOrUpdateBasket(BasketDto basket, CancellationToken ct)
        {
            var ResultBasket = await basketServices.CreateOrUpdateBasketAsync(basket, ct);
            return ToActionResult(ResultBasket);
        }
        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> DeleteBasket(String id, CancellationToken ct)
        {
            var result = await basketServices.DeleteBasketAsync(id, ct);
            return ToActionResult(result);
        }
    }
}

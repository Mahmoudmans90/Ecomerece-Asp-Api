using Ecomerece.Application.Contructs;
using Ecomerece.Application.Dto_s.Basket;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecomerece.Api.Controllers
{

    public class BasketController : BaseApiController
    {
        private readonly IBasketService basketService;

        public BasketController( IBasketService basketService)
        {
            this.basketService = basketService;
        }


        [HttpGet("{id}")]
        public async Task<ActionResult<CustomerBasketDto>> GetBaskey(string id , CancellationToken ct)
        {
            var basket = await basketService.GetBasketAsync(id, ct);
            return ToActionResult(basket);
        }


        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> GeleteBasket(string id, CancellationToken ct)
        {
            var res = await basketService.DeleteBasketAsync(id, ct);
            return ToActionResult(res);
        }

        [HttpPost]
        public async Task<ActionResult<CustomerBasketDto>> CreateBasket(CustomerBasketDto basket, CancellationToken ct) { 
        
            var basketRes = await basketService.CreateOrUpdateBasketAsync(basket, ct);
            return ToActionResult<CustomerBasketDto>(basketRes);
        }
    }
}

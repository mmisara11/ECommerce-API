using E_Commerce.Application.Contracts;
using E_Commerce.Application.DTOs.Basket;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace E_Commerce.API.Controllers
{

    public class BasketsController : ApiBaseController
    {
        private readonly IBasketService _basketService;

        public BasketsController(IBasketService basketService)
        {
            _basketService = basketService;
        }

        // GET BaseUrl/api/Baskets/{id}
        [HttpGet("{id}")]
        [ProducesResponseType(StatusCodes.Status404NotFound)]
        [ProducesResponseType(typeof(BasketDto),StatusCodes.Status200OK)]
        public async Task<ActionResult<BasketDto>> GetBasket(string id , CancellationToken ct = default)
        {
            var result = await _basketService.GetBasketAsync(id, ct: ct);
            return ToActionResult(result);
        }
        // POST BaseUrl/api/Baskets -> Body [BasketDto]
        [HttpPost]
        public async Task<ActionResult<BasketDto>> CreateOrUpdateBasket(BasketDto basket , CancellationToken ct = default)
        {
            var result = await _basketService.CreateOrUpdateBasketAsync(basket , ct: ct);
            return ToActionResult(result);
        }
        // DELETE BaseUrl/api/Baskets/id
        [HttpDelete("{id}")]
        public async Task<ActionResult<bool>> DeleteBasket(string id , CancellationToken ct = default)
        {
            var result = await _basketService.DeleteBasketAsync(id, ct: ct);
            return ToActionResult(result);
        }

    }
}

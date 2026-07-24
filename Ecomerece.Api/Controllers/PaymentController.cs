using Ecomerece.Application.Contructs;
using Ecomerece.Application.Dto_s.Basket;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecomerece.Api.Controllers
{
    
    public class PaymentController : BaseApiController
    {
        private readonly IPaymentServices paymentServices;

        public PaymentController(IPaymentServices paymentServices)
        {
            this.paymentServices = paymentServices;
        }
        [Authorize]
        [HttpPost("{basketId}")]
        public async Task<ActionResult<CustomerBasketDto>> CreateOrUpdatePaymentIntent (string basketId , CancellationToken ct)
        {
            var res = await paymentServices.CreateOrUpdatePaymentIntentAsync(basketId, ct);
            return ToActionResult(res);
        }
    }
}

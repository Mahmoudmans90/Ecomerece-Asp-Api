using Ecomerece.Application.Contructs;
using Ecomerece.Application.Dto_s.Order;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Ecomerece.Api.Controllers
{

    public class OrderController : BaseApiController
    {
        private readonly IOrderServices orderServices;

        public OrderController(IOrderServices orderServices)
        {
            this.orderServices = orderServices;
        }
        [Authorize]
        [HttpPost]
        public async Task<ActionResult<OrderToReturnDto>> CreateOrder([FromBody] OrderDto orderDto, [FromQuery] string email, CancellationToken ct) {

            return ToActionResult(await orderServices.CreateOrderAsync(orderDto, email, ct));
        }
        [HttpGet("DeliveryMethods")]
        public async Task<ActionResult<IReadOnlyList<DlivaryMethodDto>>> GetAllDelveryMethods(CancellationToken ct)
        {

            return ToActionResult(await orderServices.GetDeliveryMethodsAsync(ct));
        }
        [Authorize]
        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<OrderToReturnDto>>> GetAllOrdersByEmail([FromQuery] string email, CancellationToken ct)
        {

            return ToActionResult(await orderServices.GetOrdersByEmailAsync(email, ct));
        }
        [Authorize]
        [HttpGet("{id:guid}")]
        public async Task<ActionResult<OrderToReturnDto>> GetAllOrderByEmailAndId(Guid id ,[FromQuery] string email, CancellationToken ct)
        {

            return ToActionResult(await orderServices.GetOrderByEmailAndIdAsync(email, id, ct));
        }
    }
}

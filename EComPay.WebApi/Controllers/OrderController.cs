using EComPay.Application.Contracts;
using EComPay.Application.Abstractions;
using Microsoft.AspNetCore.Mvc;

namespace EComPay.WebApi.Controllers
{
    [ApiController]
    [Route("api/order")]
    [Produces("application/json")]
    public class OrderController : ControllerBase
    {
        private readonly IOrderService _orderService;
        private readonly ILogger<OrderController> _log;

        public OrderController(
            IOrderService orderService,
            ILogger<OrderController> log)
        {
            _orderService = orderService;
            _log = log;
        }

        /// <summary>
        /// Creates a new order and attempts balance reservation.
        /// </summary>
        [HttpPost]
        [ProducesResponseType(typeof(OrderDto), 200)]
        public async Task<IActionResult> CreateAsync([FromBody] AddOrderDto model)
        {
            _log.LogInformation("[Orders] Create request received for buyer {Buyer}", model.BuyerId);

            var created = await _orderService.OrderAsync(model);

            return Ok(created);
        }

        /// <summary>
        /// Completes an existing order by finalizing payment.
        /// </summary>
        [HttpPost("{id}/complete")]
        [ProducesResponseType(typeof(OrderDto), 200)]
        public async Task<IActionResult> CompleteAsync(string id)
        {
            _log.LogInformation("[Orders] Completion request for order {Id}", id);

            var completed = await _orderService.CompleteAsync(id);

            return Ok(completed);
        }

   

    }
}

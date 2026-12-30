using Microsoft.AspNetCore.Mvc;
using OrderService.Application.DTOs.Request;
using OrderService.Application.Features.Orders.CancelOrder;
using OrderService.Application.Features.Orders.CreateOrder;
using OrderService.Application.Features.Orders.GetOrderById;

namespace OrderService.API.Controllers
{
    [ApiController]
    [Route("api/orders")]
    public class OrdersController : ControllerBase
    {
        private readonly CreateOrderHandler _createOrderHandler;
        private readonly GetOrderByIdHandler _getOrderByIdHandler;
        private readonly CancelOrderHandler _cancelOrderHandler;

        public OrdersController(
            CreateOrderHandler createOrderHandler,
            GetOrderByIdHandler getOrderByIdHandler,
            CancelOrderHandler cancelOrderHandler)
        {
            _createOrderHandler = createOrderHandler;
            _getOrderByIdHandler = getOrderByIdHandler;
            _cancelOrderHandler = cancelOrderHandler;
        }

        // POST: api/orders
        [HttpPost]
        public async Task<IActionResult> CreateOrder(
            [FromBody] CreateOrderRequest request)
        {
            var result = await _createOrderHandler.HandleAsync(request);

            return AcceptedAtAction(
                nameof(GetOrderById),
                new { id = result.OrderId },
                new
                {
                    message = "Order created successfully and is awaiting stock confirmation.",
                    order = result
                });
        }

        // GET: api/orders/{id}
        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetOrderById(int id)
        {
            var result = await _getOrderByIdHandler.HandleAsync(id);

            return Ok(result);
        }

        // POST: api/orders/{id}/cancel
        [HttpPost("{id:int}/cancel")]
        public async Task<IActionResult> CancelOrder(int id)
        {
            await _cancelOrderHandler.HandleAsync(id);

            return Ok(new
            {
                message = "Order cancelled successfully."
            });
        }
    }
}

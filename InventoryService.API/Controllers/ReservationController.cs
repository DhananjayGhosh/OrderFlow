using InventoryService.Application.DTOs.Requests.Reservations;
using InventoryService.Application.Features.Reservations.ConfirmReservation;
using InventoryService.Application.Features.Reservations.GetReservationByOrderId;
using InventoryService.Application.Features.Reservations.ReleaseStock;
using InventoryService.Application.Features.Reservations.ReserveStock;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InventoryService.API.Controllers
{
    [Route("api/reservation")]
    [ApiController]
    public class ReservationController : ControllerBase
    {
        private readonly ReserveStockHandler _reserveHandler;
        private readonly ConfirmReservationHandler _confirmHandler;
        private readonly ReleaseStockHandler _releaseHandler;
        private readonly GetReservationByOrderIdHandler _getByOrderHandler;

        public ReservationController(
            ReserveStockHandler reserveHandler,
            ConfirmReservationHandler confirmHandler,
            ReleaseStockHandler releaseHandler,
            GetReservationByOrderIdHandler getByOrderHandler)
        {
            _reserveHandler = reserveHandler;
            _confirmHandler = confirmHandler;
            _releaseHandler = releaseHandler;
            _getByOrderHandler = getByOrderHandler;
        }

        // POST: api/Reservation/reserve
        [HttpPost("reserve")]
        public async Task<IActionResult> ReserveStock(
            [FromBody] ReserveStockRequest request)
        {
            var result = await _reserveHandler.HandleAsync(request);

            return Ok(result);
        }

        // POST: api/Reservation/confirm
        [HttpPost("confirm")]
        public async Task<IActionResult> ConfirmReservation(
            [FromBody] ConfirmReservationRequest request)
        {
            var result = await _confirmHandler.HandleAsync(request);

            return Ok(result);
        }

        // POST: api/Reservation/release
        [HttpPost("release")]
        public async Task<IActionResult> ReleaseReservation(
            [FromBody] ReleaseStockRequest request)
        {
            var result = await _releaseHandler.HandleAsync(request);

            return Ok(result);
        }

        // GET: api/Reservation/order/101
        [HttpGet("order/{orderId:int}")]
        public async Task<IActionResult> GetReservationsByOrderId(int orderId)
        {
            var request = new GetReservationByOrderIdRequest
            {
                OrderId = orderId
            };

            var result = await _getByOrderHandler.HandleAsync(request);

            return Ok(result);
        }
    }
}


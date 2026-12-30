using InventoryService.Application.DTOs.Requests.Reservations;
using InventoryService.Application.DTOs.Responses.Reservations;
using InventoryService.Application.Interfaces;

namespace InventoryService.Application.Features.Reservations.GetReservationByOrderId
{
    public class GetReservationByOrderIdHandler
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetReservationByOrderIdHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<StockReservationResponse>> HandleAsync(
            GetReservationByOrderIdRequest request)
        {
            if (request.OrderId <= 0)
                throw new ArgumentException("Invalid OrderId.");

            // 1. Retrieve all reservations for this order.
            var reservations = await _unitOfWork.StockReservations
                .GetByOrderIdAsync(request.OrderId);

            // 2. Map domain entities to response DTOs.
            return reservations.Select(reservation =>
                new StockReservationResponse
                {
                    Id = reservation.Id,
                    OrderId = reservation.OrderId,
                    ProductId = reservation.ProductId,
                    Quantity = reservation.Quantity,
                    ReservedAt = reservation.ReservedAt,
                    ReleasedAt = reservation.ReleasedAt,
                    Status = reservation.Status
                }).ToList();
        }
    }
}

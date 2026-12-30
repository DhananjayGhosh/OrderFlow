using InventoryService.Application.DTOs.Requests.Reservations;
using InventoryService.Application.DTOs.Responses.Reservations;
using InventoryService.Application.Interfaces;

namespace InventoryService.Application.Features.Reservations.ConfirmReservation
{
    public class ConfirmReservationHandler
    {
        private readonly IUnitOfWork _unitOfWork;

        public ConfirmReservationHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<StockReservationResponse> HandleAsync(
            ConfirmReservationRequest request)
        {
            // 1. Retrieve reservation using ReservationId.
            var reservation = await _unitOfWork.StockReservations
                .GetByIdAsync(request.ReservationId);

            // 2. Check whether reservation exists.
            if (reservation == null)
            {
                throw new KeyNotFoundException(
                    $"Reservation not found: {request.ReservationId}");
            }

            // 3. Confirm reservation using Domain business method.
            reservation.Confirm();

            // 4. Commit changes.
            await _unitOfWork.SaveChangesAsync();

            // 5. Return reservation response.
            return new StockReservationResponse
            {
                Id = reservation.Id,
                OrderId = reservation.OrderId,
                ProductId = reservation.ProductId,
                Quantity = reservation.Quantity,
                ReservedAt = reservation.ReservedAt,
                ReleasedAt = reservation.ReleasedAt,
                Status = reservation.Status
            };
        }
    }
}

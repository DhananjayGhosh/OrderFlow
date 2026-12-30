
using InventoryService.Application.DTOs.Requests.Reservations;
using InventoryService.Application.DTOs.Responses.Reservations;
using InventoryService.Application.Interfaces;
using InventoryService.Domain.Enums;

namespace InventoryService.Application.Features.Reservations.ReleaseStock
{
    public class ReleaseStockHandler
    {
        private readonly IUnitOfWork _unitOfWork;

        public ReleaseStockHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        // Existing API method: Release using ReservationId.
        public async Task<StockReservationResponse> HandleAsync(
            ReleaseStockRequest request)
        {
            var reservation = await _unitOfWork.StockReservations
                .GetByIdAsync(request.ReservationId);

            if (reservation == null)
            {
                throw new KeyNotFoundException(
                    $"Reservation not found: {request.ReservationId}");
            }

            await ReleaseReservationAsync(reservation);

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

        // New event-driven method: Release using OrderId and ProductId.
        public async Task HandleByOrderAndProductAsync(
            int orderId,
            int productId)
        {
            var reservation = await _unitOfWork.StockReservations
                .GetByOrderIdAndProductIdAsync(orderId, productId);

            if (reservation == null)
            {
                throw new KeyNotFoundException(
                    $"Reservation not found for OrderId: {orderId}, ProductId: {productId}");
            }

            await ReleaseReservationAsync(reservation);
        }

        // Shared release logic.
        private async Task ReleaseReservationAsync(
            InventoryService.Domain.Entities.StockReservation reservation)
        {
            if (reservation.Status == ReservationStatus.Released)
                return;

            var inventoryProduct = await _unitOfWork.InventoryProducts
                .GetByProductIdAsync(reservation.ProductId);

            if (inventoryProduct == null)
            {
                throw new KeyNotFoundException(
                    $"Inventory not found for ProductId: {reservation.ProductId}");
            }

            inventoryProduct.ReleaseStock(reservation.Quantity);

            reservation.Release();

            await _unitOfWork.SaveChangesAsync();
        }
    }
}

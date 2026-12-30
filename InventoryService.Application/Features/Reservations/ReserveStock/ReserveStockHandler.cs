using InventoryService.Application.DTOs.Requests.Reservations;
using InventoryService.Application.DTOs.Responses.Reservations;
using InventoryService.Application.Interfaces;
using InventoryService.Domain.Entities;

namespace InventoryService.Application.Features.Reservations.ReserveStock
{
    public class ReserveStockHandler
    {
        private readonly IUnitOfWork _unitOfWork;

        public ReserveStockHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<StockReservationResponse> HandleAsync(
            ReserveStockRequest request)
        {
            // 1. Check whether this order already has a reservation
            // for this product.
            var existingReservation = await _unitOfWork.StockReservations
                .GetByOrderIdAndProductIdAsync(
                    request.OrderId,
                    request.ProductId);

            if (existingReservation != null)
            {
                return new StockReservationResponse
                {
                    Id = existingReservation.Id,
                    OrderId = existingReservation.OrderId,
                    ProductId = existingReservation.ProductId,
                    Quantity = existingReservation.Quantity,
                    ReservedAt = existingReservation.ReservedAt,
                    ReleasedAt = existingReservation.ReleasedAt,
                    Status = existingReservation.Status
                };
            }

            // 2. Retrieve inventory using ProductId.
            var inventoryProduct = await _unitOfWork.InventoryProducts
                .GetByProductIdAsync(request.ProductId);

            // 3. Check whether inventory exists.
            if (inventoryProduct == null)
            {
                throw new KeyNotFoundException(
                    $"Inventory not found for ProductId: {request.ProductId}");
            }

            // 4. Reserve stock.
            inventoryProduct.ReserveStock(request.Quantity);

            // 5. Create a stock reservation record.
            var reservation = new StockReservation(
                request.OrderId,
                request.ProductId,
                request.Quantity);

            // 6. Add reservation.
            await _unitOfWork.StockReservations.AddAsync(reservation);

            // 7. Save inventory and reservation together.
            await _unitOfWork.SaveChangesAsync();

            // 8. Return response.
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
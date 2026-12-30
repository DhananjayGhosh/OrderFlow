using InventoryService.Domain.Entities;

namespace InventoryService.Application.Interfaces.Repositories
{
    public interface IStockReservationRepository
    {
        // Get a reservation using its primary key (Id).
        Task<StockReservation?> GetByIdAsync(int reservationId);

        // Get a reservation for a specific order and product.
        Task<StockReservation?> GetByOrderIdAndProductIdAsync(
            int orderId,
            int productId);

        // Get all reservations associated with an order.
        Task<IEnumerable<StockReservation>> GetByOrderIdAsync(int orderId);

        // Add a new stock reservation.
        Task AddAsync(StockReservation reservation);
    }
}

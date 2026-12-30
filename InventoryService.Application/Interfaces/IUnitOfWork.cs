using InventoryService.Application.Interfaces.Repositories;

namespace InventoryService.Application.Interfaces
{
    public interface IUnitOfWork
    {
        // Repository for inventory products.
        IInventoryProductRepository InventoryProducts { get; }

        // Repository for stock reservations.
        IStockReservationRepository StockReservations { get; }

        // Commit all pending changes to the database.
        Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default);
    }
}

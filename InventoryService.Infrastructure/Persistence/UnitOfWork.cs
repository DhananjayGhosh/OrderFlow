using InventoryService.Application.Interfaces;
using InventoryService.Application.Interfaces.Repositories;
using InventoryService.Infrastructure.Persistence.Repositories;

namespace InventoryService.Infrastructure.Persistence
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly InventoryDbContext _context;

        public IInventoryProductRepository InventoryProducts { get; }

        public IStockReservationRepository StockReservations { get; }

        public UnitOfWork(InventoryDbContext context)
        {
            _context = context;

            InventoryProducts =
                new InventoryProductRepository(_context);

            StockReservations =
                new StockReservationRepository(_context);
        }

        public async Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            return await _context.SaveChangesAsync(cancellationToken);
        }
    }
}

using InventoryService.Application.Interfaces.Repositories;
using InventoryService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventoryService.Infrastructure.Persistence.Repositories
{
    public class StockReservationRepository : IStockReservationRepository
    {
        private readonly InventoryDbContext _context;

        public StockReservationRepository(InventoryDbContext context)
        {
            _context = context;
        }

        public async Task<StockReservation?> GetByIdAsync(int reservationId)
        {
            return await _context.StockReservations
                .FirstOrDefaultAsync(x => x.Id == reservationId);
        }

        public async Task<StockReservation?> GetByOrderIdAndProductIdAsync(
            int orderId, int productId)
        {
            return await _context.StockReservations
                .FirstOrDefaultAsync(x =>
                    x.OrderId == orderId &&
                    x.ProductId == productId);
        }

        public async Task<IEnumerable<StockReservation>> GetByOrderIdAsync(
            int orderId)
        {
            return await _context.StockReservations
                .AsNoTracking()
                .Where(x => x.OrderId == orderId)
                .ToListAsync();
        }

        public async Task AddAsync(StockReservation reservation)
        {
            await _context.StockReservations.AddAsync(reservation);
        }
    }
}

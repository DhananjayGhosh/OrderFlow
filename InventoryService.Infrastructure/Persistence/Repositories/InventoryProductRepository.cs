

using InventoryService.Application.Interfaces.Repositories;
using InventoryService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace InventoryService.Infrastructure.Persistence.Repositories
{
    public class InventoryProductRepository : IInventoryProductRepository
    {
        private readonly InventoryDbContext _context;

        public InventoryProductRepository(InventoryDbContext context)
        {
            _context = context;
        }

        public async Task<InventoryProduct?> GetByProductIdAsync(int productId)
        {
            return await _context.InventoryProducts
                .FirstOrDefaultAsync(x => x.ProductId == productId);
        }

        public async Task AddAsync(InventoryProduct inventoryProduct)
        {
            await _context.InventoryProducts.AddAsync(inventoryProduct);
        }

        public async Task<bool> ExistsAsync(int productId)
        {
            return await _context.InventoryProducts
                .AnyAsync(x => x.ProductId == productId);
        }

        public async Task<IEnumerable<InventoryProduct>> GetAllAsync()
        {
            return await _context.InventoryProducts
                .AsNoTracking()
                .ToListAsync();
        }
    }
}

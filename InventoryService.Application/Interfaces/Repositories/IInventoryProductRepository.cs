using InventoryService.Domain.Entities;

namespace InventoryService.Application.Interfaces.Repositories
{
    public interface IInventoryProductRepository
    {
        Task<InventoryProduct?> GetByProductIdAsync(int productId);

        Task<IEnumerable<InventoryProduct>> GetAllAsync();

        Task AddAsync(InventoryProduct inventoryProduct);

        Task<bool> ExistsAsync(int productId);
    }
}

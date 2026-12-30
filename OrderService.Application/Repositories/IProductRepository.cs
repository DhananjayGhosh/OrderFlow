using OrderService.Domain.Entities;

namespace OrderService.Application.Repositories
{
    public interface IProductRepository
    {
        Task<Product?> GetByIdAsync(int productId);

        Task AddAsync(Product product);

        Task<bool> ExistsAsync(int productId);
    }
}

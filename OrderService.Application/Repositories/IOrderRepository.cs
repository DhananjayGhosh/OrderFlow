using OrderService.Domain.Entities;

namespace OrderService.Application.Repositories
{
    public interface IOrderRepository
    {
        Task AddAsync(Order order);
        Task<Order?> GetByIdAsync(int orderId);
    }
}

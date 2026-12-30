using OrderService.Application.Persistance;
using OrderService.Application.Repositories;

namespace OrderService.Application.Features.Orders.CancelOrder
{
    public class CancelOrderHandler
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CancelOrderHandler(
            IOrderRepository orderRepository,
            IUnitOfWork unitOfWork)
        {
            _orderRepository = orderRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task HandleAsync(int orderId)
        {
            if (orderId <= 0)
                throw new ArgumentException("Invalid order ID.");

            var order = await _orderRepository.GetByIdAsync(orderId);

            if (order == null)
                throw new KeyNotFoundException(
                    $"Order {orderId} was not found.");

            order.Cancel();

            await _unitOfWork.SaveChangesAsync();
        }
    }
}

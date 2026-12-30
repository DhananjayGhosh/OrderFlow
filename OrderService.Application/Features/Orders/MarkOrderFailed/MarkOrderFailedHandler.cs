
using OrderFlow.Contracts.Inventory;
using OrderService.Application.Messaging;
using OrderService.Application.Persistance;
using OrderService.Application.Repositories;
using OrderService.Domain.Enums;

namespace OrderService.Application.Features.Orders.MarkOrderFailed
{
    public class MarkOrderFailedHandler
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMessagePublisher _messagePublisher;

        public MarkOrderFailedHandler(
            IOrderRepository orderRepository,
            IUnitOfWork unitOfWork,
            IMessagePublisher messagePublisher)
        {
            _orderRepository = orderRepository;
            _unitOfWork = unitOfWork;
            _messagePublisher = messagePublisher;
        }

        public async Task HandleAsync(
            int orderId,
            CancellationToken cancellationToken = default)
        {
            var order = await _orderRepository.GetByIdAsync(orderId);

            if (order == null)
            {
                throw new KeyNotFoundException(
                    $"Order with ID {orderId} was not found.");
            }

            // Ignore duplicate failure events.
            if (order.Status == OrderStatus.Failed)
                return;

            // Mark the order as failed.
            order.Fail();

            // Save the failed status first.
            await _unitOfWork.SaveChangesAsync(cancellationToken);

            // Find products whose stock was successfully reserved.
            var reservedItems = order.OrderItems
                .Where(x => x.IsStockReserved)
                .ToList();

            // Request InventoryService to release each reservation.
            foreach (var item in reservedItems)
            {
                var releaseEvent = new ReleaseStockRequested
                {
                    OrderId = order.OrderId,
                    ProductId = item.ProductId,
                    Reason = "Order failed because another product reservation failed."
                };

                await _messagePublisher.PublishAsync(
                    releaseEvent,
                    cancellationToken);
            }
        }
    }
}

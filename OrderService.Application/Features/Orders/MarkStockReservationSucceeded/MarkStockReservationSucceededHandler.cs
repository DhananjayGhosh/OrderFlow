
using OrderFlow.Contracts.Inventory;
using OrderService.Application.Messaging;
using OrderService.Application.Persistance;
using OrderService.Application.Repositories;
using OrderService.Domain.Enums;

namespace OrderService.Application.Features.Orders.MarkStockReservationSucceeded
{
    public class MarkStockReservationSucceededHandler
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IUnitOfWork _unitOfWork;
        private readonly IMessagePublisher _messagePublisher;

        public MarkStockReservationSucceededHandler(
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
            int productId,
            CancellationToken cancellationToken = default)
        {
            var order = await _orderRepository.GetByIdAsync(orderId);

            if (order == null)
            {
                throw new KeyNotFoundException(
                    $"Order with ID {orderId} was not found.");
            }

            // If the order already failed, release this late reservation.
            if (order.Status == OrderStatus.Failed)
            {
                var releaseEvent = new ReleaseStockRequested
                {
                    OrderId = orderId,
                    ProductId = productId,
                    Reason = "Order already failed before stock reservation succeeded event was processed."
                };

                await _messagePublisher.PublishAsync(
                    releaseEvent,
                    cancellationToken);

                return;
            }

            // Normal successful reservation processing.
            order.MarkStockReservationSucceeded(productId);

            await _unitOfWork.SaveChangesAsync(cancellationToken);
        }
    }
}

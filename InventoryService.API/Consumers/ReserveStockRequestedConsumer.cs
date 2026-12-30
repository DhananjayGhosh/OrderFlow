
using InventoryService.Application.DTOs.Requests.Reservations;
using InventoryService.Application.Features.Reservations.ReserveStock;
using MassTransit;
using OrderFlow.Contracts.Inventory;

namespace InventoryService.API.Consumers
{
    public class ReserveStockRequestedConsumer : IConsumer<ReserveStockRequested>
    {
        private readonly ReserveStockHandler _reserveStockHandler;
        private readonly IPublishEndpoint _publishEndpoint;

        public ReserveStockRequestedConsumer(
            ReserveStockHandler reserveStockHandler,
            IPublishEndpoint publishEndpoint)
        {
            _reserveStockHandler = reserveStockHandler;
            _publishEndpoint = publishEndpoint;
        }

        public async Task Consume(
            ConsumeContext<ReserveStockRequested> context)
        {
            var message = context.Message;

            try
            {
                var request = new ReserveStockRequest
                {
                    OrderId = message.OrderId,
                    ProductId = message.ProductId,
                    Quantity = message.Quantity
                };

                var reservation =
                    await _reserveStockHandler.HandleAsync(request);

                var successEvent = new StockReservationSucceeded
                {
                    OrderId = reservation.OrderId,
                    ProductId = reservation.ProductId,
                    Quantity = reservation.Quantity,
                    ReservedAt = reservation.ReservedAt
                };

                await _publishEndpoint.Publish(
                    successEvent,
                    context.CancellationToken);
            }
            catch (InvalidOperationException ex)
            {
                await PublishFailureAsync(message, ex.Message, context);
            }
            catch (KeyNotFoundException ex)
            {
                await PublishFailureAsync(message, ex.Message, context);
            }
        }

        private async Task PublishFailureAsync(
            ReserveStockRequested message,
            string reason,
            ConsumeContext<ReserveStockRequested> context)
        {
            var failureEvent = new StockReservationFailed
            {
                OrderId = message.OrderId,
                ProductId = message.ProductId,
                Quantity = message.Quantity,
                FailureReason = reason
            };

            await _publishEndpoint.Publish(
                failureEvent,
                context.CancellationToken);

            Console.WriteLine(
                $"Order {message.OrderId}: stock reservation failed for Product {message.ProductId}. Reason: {reason}");
        }
    }
}

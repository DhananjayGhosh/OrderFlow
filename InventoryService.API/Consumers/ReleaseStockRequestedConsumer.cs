
using InventoryService.Application.Features.Reservations.ReleaseStock;
using MassTransit;
using OrderFlow.Contracts.Inventory;

namespace InventoryService.API.Consumers
{
    public class ReleaseStockRequestedConsumer
        : IConsumer<ReleaseStockRequested>
    {
        private readonly ReleaseStockHandler _releaseStockHandler;

        public ReleaseStockRequestedConsumer(
            ReleaseStockHandler releaseStockHandler)
        {
            _releaseStockHandler = releaseStockHandler;
        }

        public async Task Consume(
            ConsumeContext<ReleaseStockRequested> context)
        {
            var message = context.Message;

            await _releaseStockHandler.HandleByOrderAndProductAsync(
                message.OrderId,
                message.ProductId);

            Console.WriteLine(
                $"Stock released successfully for Order {message.OrderId}, Product {message.ProductId}. Reason: {message.Reason}");
        }
    }
}

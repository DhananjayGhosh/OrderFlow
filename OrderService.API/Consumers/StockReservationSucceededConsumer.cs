
using MassTransit;
using OrderFlow.Contracts.Inventory;
using OrderService.Application.Features.Orders.MarkStockReservationSucceeded;

namespace OrderService.API.Consumers
{
    public class StockReservationSucceededConsumer
        : IConsumer<StockReservationSucceeded>
    {
        private readonly MarkStockReservationSucceededHandler _handler;

        public StockReservationSucceededConsumer(
            MarkStockReservationSucceededHandler handler)
        {
            _handler = handler;
        }

        public async Task Consume(
            ConsumeContext<StockReservationSucceeded> context)
        {
            var message = context.Message;

            await _handler.HandleAsync(
                message.OrderId,
                message.ProductId,
                context.CancellationToken);

            Console.WriteLine(
                $"Order {message.OrderId}: stock reservation succeeded for Product {message.ProductId}.");
        }
    }
}

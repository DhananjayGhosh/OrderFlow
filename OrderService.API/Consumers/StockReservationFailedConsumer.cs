
using MassTransit;
using OrderFlow.Contracts.Inventory;
using OrderService.Application.Features.Orders.MarkOrderFailed;

namespace OrderService.API.Consumers
{
    public class StockReservationFailedConsumer
        : IConsumer<StockReservationFailed>
    {
        private readonly MarkOrderFailedHandler _handler;

        public StockReservationFailedConsumer(
            MarkOrderFailedHandler handler)
        {
            _handler = handler;
        }

        public async Task Consume(
            ConsumeContext<StockReservationFailed> context)
        {
            var message = context.Message;

            await _handler.HandleAsync(
                message.OrderId,
                context.CancellationToken);

            Console.WriteLine(
                $"Order {message.OrderId} marked as FAILED because Product {message.ProductId} reservation failed. Reason: {message.FailureReason}");
        }
    }
}

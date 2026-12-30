using System.Text.Json;
using OrderFlow.Contracts.Inventory;
using OrderService.Application.DTOs.Request;
using OrderService.Application.DTOs.Response;
using OrderService.Application.Persistance;
using OrderService.Application.Repositories;
using OrderService.Domain;
using OrderService.Domain.Entities;

namespace OrderService.Application.Features.Orders.CreateOrder
{
    public class CreateOrderHandler
    {
        private readonly IOrderRepository _orderRepository;
        private readonly IProductRepository _productRepository;
        private readonly IOutboxRepository _outboxRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateOrderHandler(
            IOrderRepository orderRepository,
            IProductRepository productRepository,
            IOutboxRepository outboxRepository,
            IUnitOfWork unitOfWork)
        {
            _orderRepository = orderRepository;
            _productRepository = productRepository;
            _outboxRepository = outboxRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<OrderResponse> HandleAsync(
            CreateOrderRequest request)
        {
            ArgumentNullException.ThrowIfNull(request);

            if (request.CustomerId <= 0)
                throw new ArgumentException("Invalid customer ID.");

            if (request.Items == null || request.Items.Count == 0)
                throw new ArgumentException(
                    "Order must contain at least one item.");

            var order = new Order(request.CustomerId);

            foreach (var item in request.Items)
            {
                if (item.ProductId <= 0)
                    throw new ArgumentException("Invalid product ID.");

                if (item.Quantity <= 0)
                    throw new ArgumentException(
                        "Quantity must be greater than zero.");

                var product = await _productRepository
                    .GetByIdAsync(item.ProductId);

                if (product == null)
                    throw new KeyNotFoundException(
                        $"Product {item.ProductId} was not found.");

                order.AddItem(product, item.Quantity);
            }

            await _unitOfWork.BeginTransactionAsync();

            try
            {
                // 1. Add the order.
                await _orderRepository.AddAsync(order);

                // 2. Save the order to generate its MySQL OrderId.
                await _unitOfWork.SaveChangesAsync();

                // 3. Create an Outbox message for each order item.
                foreach (var item in order.OrderItems)
                {
                    var message = new ReserveStockRequested
                    {
                        OrderId = order.OrderId,
                        ProductId = item.ProductId,
                        Quantity = item.Quantity
                    };

                    var outboxMessage = new OutboxMessage(
                        typeof(ReserveStockRequested).FullName!,
                        JsonSerializer.Serialize(message));

                    await _outboxRepository.AddAsync(outboxMessage);
                }

                // 4. Save all Outbox messages.
                await _unitOfWork.SaveChangesAsync();

                // 5. Commit the order and Outbox messages together.
                await _unitOfWork.CommitTransactionAsync();
            }
            catch
            {
                await _unitOfWork.RollbackTransactionAsync();
                throw;
            }

            // 6. Return the order response.
            return new OrderResponse
            {
                OrderId = order.OrderId,
                CustomerId = order.CustomerId,
                TotalAmount = order.TotalAmount,
                Status = order.Status,
                CreatedAt = order.CreatedAt,

                Items = order.OrderItems.Select(item =>
                    new OrderItemResponse
                    {
                        ProductId = item.ProductId,
                        ProductName = item.Product.Name,
                        Quantity = item.Quantity,
                        UnitPrice = item.UnitPrice,
                        SubTotal = item.SubTotal
                    }).ToList()
            };
        }
    }
}
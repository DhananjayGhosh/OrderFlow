using OrderService.Application.DTOs.Response;
using OrderService.Application.Repositories;

namespace OrderService.Application.Features.Orders.GetOrderById
{
    public class GetOrderByIdHandler
    {
        private readonly IOrderRepository _orderRepository;

        public GetOrderByIdHandler(
            IOrderRepository orderRepository)
        {
            _orderRepository = orderRepository;
        }

        public async Task<OrderResponse> HandleAsync(int orderId)
        {
            if (orderId <= 0)
                throw new ArgumentException("Invalid order ID.");

            var order = await _orderRepository.GetByIdAsync(orderId);

            if (order == null)
                throw new KeyNotFoundException(
                    $"Order {orderId} was not found.");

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

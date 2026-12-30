using OrderService.Domain.Enums;

namespace OrderService.Application.DTOs.Response
{
    public class OrderResponse
    {
        public int OrderId { get; set; }

        public int CustomerId { get; set; }

        public decimal TotalAmount { get; set; }

        public OrderStatus Status { get; set; }

        public DateTime CreatedAt { get; set; }

        public List<OrderItemResponse> Items { get; set; } = new();
    }
}

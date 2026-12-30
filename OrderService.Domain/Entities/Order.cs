using OrderService.Domain.Enums;

namespace OrderService.Domain.Entities
{
    public class Order
    {
        private readonly List<OrderItem> _orderItems = new();

        public int OrderId { get; private set; }

        public int CustomerId { get; private set; }

        public decimal TotalAmount { get; private set; }

        public OrderStatus Status { get; private set; }

        public DateTime CreatedAt { get; private set; }

        public IReadOnlyCollection<OrderItem> OrderItems => _orderItems.AsReadOnly();

        private Order()
        {
        }

        public Order(int customerId)
        {
            if (customerId <= 0)
                throw new ArgumentException("Invalid customer ID.");

            CustomerId = customerId;
            Status = OrderStatus.Pending;
            CreatedAt = DateTime.Now;
        }

        public void AddItem(Product product, int quantity)
        {
            if (Status != OrderStatus.Pending)
                throw new InvalidOperationException(
                    "Items can only be added to pending orders.");

            var orderItem = new OrderItem(product, quantity);

            _orderItems.Add(orderItem);

            CalculateTotal();
        }


        public void Confirm()
        {
            if (Status != OrderStatus.Pending)
                throw new InvalidOperationException(
                    "Only pending orders can be confirmed.");

            Status = OrderStatus.Confirmed;
        }

        public void Fail()
        {
            // Duplicate failure events should not cause an error.
            if (Status == OrderStatus.Failed)
                return;

            if (Status != OrderStatus.Pending)
                throw new InvalidOperationException(
                    "Only pending orders can be marked as failed.");

            Status = OrderStatus.Failed;
        }


        public void Cancel()
        {
            if (Status != OrderStatus.Pending)
                throw new InvalidOperationException(
                    "Only pending orders can be cancelled.");

            Status = OrderStatus.Cancelled;
        }

        private void CalculateTotal()
        {
            TotalAmount = _orderItems.Sum(x => x.SubTotal);
        }


        public void MarkStockReservationSucceeded(int productId)
        {
            if (Status == OrderStatus.Confirmed)
                return;

            if (Status != OrderStatus.Pending)
                throw new InvalidOperationException(
                    "Stock reservation can only be updated for pending orders.");

            var orderItem = _orderItems.FirstOrDefault(
                x => x.ProductId == productId && !x.IsStockReserved);

            if (orderItem == null)
                throw new KeyNotFoundException(
                    $"Pending order item for product {productId} was not found.");

            orderItem.MarkStockReserved();

            // Confirm only when every order item has reserved stock.
            if (_orderItems.Count > 0 &&
                _orderItems.All(x => x.IsStockReserved))
            {
                Confirm();
            }
        }

    }
}

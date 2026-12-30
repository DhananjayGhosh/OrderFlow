namespace OrderService.Domain.Entities
{
    public class OrderItem
    {
        public int OrderItemId { get; private set; }

        public int ProductId { get; private set; }

        public int Quantity { get; private set; }

        public decimal UnitPrice { get; private set; }

        public decimal SubTotal { get; private set; }

        public bool IsStockReserved { get; private set; }

        public Product Product { get; private set; }

        private OrderItem()
        {
        }

        public OrderItem(Product product, int quantity)
        {
            if (product == null)
                throw new ArgumentNullException(nameof(product));

            if (quantity <= 0)
                throw new ArgumentException("Quantity must be greater than zero.");

            ProductId = product.ProductId;
            Product = product;
            Quantity = quantity;
            UnitPrice = product.Price;

            SubTotal = UnitPrice * Quantity;
            IsStockReserved = false;
        }

        public void MarkStockReserved()
        {
            IsStockReserved = true;
        }
    }
}

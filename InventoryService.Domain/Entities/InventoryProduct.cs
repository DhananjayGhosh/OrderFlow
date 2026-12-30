namespace InventoryService.Domain.Entities
{
    public class InventoryProduct
    {
        public int InventoryProductId { get; private set; }

        // Reference to the product managed by OrderService
        public int ProductId { get; private set; }

        public int AvailableQuantity { get; private set; }

        public int ReservedQuantity { get; private set; }

        // EF Core requires a parameterless constructor
        private InventoryProduct()
        {
        }

        public InventoryProduct(
            int productId,
            int initialQuantity)
        {
            if (productId <= 0)
                throw new ArgumentException("Invalid product ID.");

            if (initialQuantity < 0)
                throw new ArgumentException(
                    "Initial stock cannot be negative.");

            ProductId = productId;
            AvailableQuantity = initialQuantity;
            ReservedQuantity = 0;
        }

        // Reserve stock when an order is placed
        public void ReserveStock(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException(
                    "Reservation quantity must be greater than zero.");

            if (AvailableQuantity < quantity)
                throw new InvalidOperationException(
                    "Insufficient stock available.");

            AvailableQuantity -= quantity;
            ReservedQuantity += quantity;
        }

        // Release previously reserved stock
        public void ReleaseStock(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException(
                    "Release quantity must be greater than zero.");

            if (ReservedQuantity < quantity)
                throw new InvalidOperationException(
                    "Cannot release more stock than reserved.");

            ReservedQuantity -= quantity;
            AvailableQuantity += quantity;
        }

        // Add new stock to inventory
        public void AddStock(int quantity)
        {
            if (quantity <= 0)
                throw new ArgumentException(
                    "Stock quantity must be greater than zero.");

            AvailableQuantity += quantity;
        }
    }
}

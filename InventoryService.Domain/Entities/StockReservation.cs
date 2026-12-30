using InventoryService.Domain.Enums;

namespace InventoryService.Domain.Entities
{
    public class StockReservation
    {
        // Unique reservation identifier
        public int Id { get; private set; }

        // Order that requested this reservation
        public int OrderId { get; private set; }

        // Product for which stock is reserved
        public int ProductId { get; private set; }

        // Number of units reserved
        public int Quantity { get; private set; }

        // When the reservation was created
        public DateTime ReservedAt { get; private set; }

        // When the reservation was released
        public DateTime? ReleasedAt { get; private set; }

        // Current reservation status
        public ReservationStatus Status { get; private set; }

        // EF Core private constructor
        private StockReservation()
        {
        }

        // Create a new stock reservation
        public StockReservation(
            int orderId,
            int productId,
            int quantity)
        {
            if (orderId <= 0)
                throw new ArgumentException(
                    "OrderId must be greater than zero.");

            if (productId <= 0)
                throw new ArgumentException(
                    "ProductId must be greater than zero.");

            if (quantity <= 0)
                throw new ArgumentException(
                    "Quantity must be greater than zero.");


            OrderId = orderId;
            ProductId = productId;
            Quantity = quantity;

            ReservedAt = DateTime.Now;
            ReleasedAt = null;

            Status = ReservationStatus.Reserved;
        }

        // Release reserved stock
        public void Release()
        {
            if (Status != ReservationStatus.Reserved)
            {
                throw new InvalidOperationException(
                    "Only reserved stock can be released.");
            }

            Status = ReservationStatus.Released;
            ReleasedAt = DateTime.Now;
        }

        // Confirm the reservation
        public void Confirm()
        {
            if (Status != ReservationStatus.Reserved)
            {
                throw new InvalidOperationException(
                    "Only reserved stock can be confirmed.");
            }

            Status = ReservationStatus.Confirmed;
        }
    }
}

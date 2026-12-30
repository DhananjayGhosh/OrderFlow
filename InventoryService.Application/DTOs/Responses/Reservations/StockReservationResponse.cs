using InventoryService.Domain.Enums;

namespace InventoryService.Application.DTOs.Responses.Reservations
{
    public class StockReservationResponse
    {
        public int Id { get; set; }

        public int OrderId { get; set; }

        public int ProductId { get; set; }

        public int Quantity { get; set; }

        public DateTime ReservedAt { get; set; }

        public DateTime? ReleasedAt { get; set; }

        public ReservationStatus Status { get; set; }
    }
}

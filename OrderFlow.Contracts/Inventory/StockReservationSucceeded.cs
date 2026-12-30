namespace OrderFlow.Contracts.Inventory
{
    public record StockReservationSucceeded
    {
        public int OrderId { get; init; }
        public int ProductId { get; init; }
        public int Quantity { get; init; }
        public DateTime ReservedAt { get; init; }
    }
}

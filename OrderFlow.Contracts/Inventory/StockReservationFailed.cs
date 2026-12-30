namespace OrderFlow.Contracts.Inventory
{
    public record StockReservationFailed
    {
        public int OrderId { get; init; }

        public int ProductId { get; init; }

        public int Quantity { get; init; }

        public string FailureReason { get; init; } = string.Empty;
    }
}

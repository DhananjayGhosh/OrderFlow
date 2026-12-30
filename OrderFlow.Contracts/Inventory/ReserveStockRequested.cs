namespace OrderFlow.Contracts.Inventory
{
    public record ReserveStockRequested
    {
        public int OrderId { get; init; }

        public int ProductId { get; init; }

        public int Quantity { get; init; }
    }
}

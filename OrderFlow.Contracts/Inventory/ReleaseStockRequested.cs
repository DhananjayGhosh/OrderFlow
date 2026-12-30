namespace OrderFlow.Contracts.Inventory
{
    public record ReleaseStockRequested
    {
        public int OrderId { get; init; }

        public int ProductId { get; init; }

        public string Reason { get; init; } = string.Empty;
    }
}

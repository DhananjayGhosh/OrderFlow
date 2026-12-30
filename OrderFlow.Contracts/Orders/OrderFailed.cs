namespace OrderFlow.Contracts.Orders
{
    public class OrderFailed
    {
        public int OrderId { get; set; }

        public int CustomerId { get; set; }

        public decimal TotalAmount { get; set; }

        public string Reason { get; set; } = string.Empty;
    }
}

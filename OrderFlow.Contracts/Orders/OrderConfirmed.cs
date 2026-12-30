namespace OrderFlow.Contracts.Orders
{
    public class OrderConfirmed
    {
        public int OrderId { get; set; }

        public int CustomerId { get; set; }

        public decimal TotalAmount { get; set; }
    }
}

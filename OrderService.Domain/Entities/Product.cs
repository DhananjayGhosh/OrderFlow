namespace OrderService.Domain.Entities
{
    public class Product
    {
        public int ProductId { get; private set; }

        public string Name { get; private set; }

        public string Description { get; private set; }

        public decimal Price { get; private set; }

        private Product()
        {
        }

        public Product(string name, string description, decimal price)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Product name is required.");

            if (price <= 0)
                throw new ArgumentException("Product price must be greater than zero.");

            Name = name;
            Description = description;
            Price = price;
        }

        public void UpdatePrice(decimal price)
        {
            if (price <= 0)
                throw new ArgumentException("Invalid product price.");

            Price = price;
        }
    }
}

namespace InventoryService.Application.DTOs.Responses.Inventory
{
    public class InventoryProductResponse
    {
        public int InventoryProductId { get; set; }

        public int ProductId { get; set; }

        public int AvailableQuantity { get; set; }

        public int ReservedQuantity { get; set; }
    }
}

namespace InventoryService.Application.DTOs.Requests.Inventory
{
    public class UpdateInventoryProductRequest
    {
        public int ProductId { get; set; }

        public int Quantity { get; set; }
    }
}

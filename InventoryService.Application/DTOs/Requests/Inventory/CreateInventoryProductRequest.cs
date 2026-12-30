namespace InventoryService.Application.DTOs.Requests.Inventory
{
    public class CreateInventoryProductRequest
    {
        public int ProductId { get; set; }

        public int InitialQuantity { get; set; }
    }
}

using InventoryService.Application.DTOs.Requests.Inventory;
using InventoryService.Application.DTOs.Responses.Inventory;
using InventoryService.Application.Interfaces;

namespace InventoryService.Application.Features.Inventory.UpdateInventoryProduct
{
    public class UpdateInventoryProductHandler
    {
        private readonly IUnitOfWork _unitOfWork;

        public UpdateInventoryProductHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<InventoryProductResponse> HandleAsync(
            UpdateInventoryProductRequest request)
        {
            // Retrieve inventory using ProductId.
            var inventoryProduct = await _unitOfWork.InventoryProducts
                .GetByProductIdAsync(request.ProductId);

            // Check whether inventory exists.
            if (inventoryProduct == null)
            {
                throw new KeyNotFoundException(
                    $"Inventory not found for ProductId: {request.ProductId}");
            }

            // Add stock using the Domain business method.
            inventoryProduct.AddStock(request.Quantity);

            // Commit changes.
            await _unitOfWork.SaveChangesAsync();

            // Return updated inventory.
            return new InventoryProductResponse
            {
                InventoryProductId = inventoryProduct.InventoryProductId,
                ProductId = inventoryProduct.ProductId,
                AvailableQuantity = inventoryProduct.AvailableQuantity,
                ReservedQuantity = inventoryProduct.ReservedQuantity
            };
        }
    }
}

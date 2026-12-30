using InventoryService.Application.DTOs.Responses.Inventory;
using InventoryService.Application.Interfaces;

namespace InventoryService.Application.Features.Inventory.GetInventoryProductById
{
    public class GetInventoryProductByIdHandler
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetInventoryProductByIdHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<InventoryProductResponse> HandleAsync(
            int productId)
        {
            // Retrieve inventory using ProductId.
            var inventoryProduct = await _unitOfWork.InventoryProducts
                .GetByProductIdAsync(productId);

            // Check whether inventory exists.
            if (inventoryProduct == null)
            {
                throw new KeyNotFoundException(
                    $"Inventory not found for ProductId: {productId}");
            }

            // Convert Domain entity into Response DTO.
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

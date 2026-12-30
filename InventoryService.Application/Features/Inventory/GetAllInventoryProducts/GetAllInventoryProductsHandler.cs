using InventoryService.Application.DTOs.Responses.Inventory;
using InventoryService.Application.Interfaces;

namespace InventoryService.Application.Features.Inventory.GetAllInventoryProducts
{
    public class GetAllInventoryProductsHandler
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetAllInventoryProductsHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<IEnumerable<InventoryProductResponse>> HandleAsync()
        {
            // Retrieve all inventory products.
            var inventoryProducts = await _unitOfWork.InventoryProducts
                .GetAllAsync();

            // Convert Domain entities into Response DTOs.
            return inventoryProducts.Select(product =>
                new InventoryProductResponse
                {
                    InventoryProductId = product.InventoryProductId,
                    ProductId = product.ProductId,
                    AvailableQuantity = product.AvailableQuantity,
                    ReservedQuantity = product.ReservedQuantity
                });
        }
    }
}

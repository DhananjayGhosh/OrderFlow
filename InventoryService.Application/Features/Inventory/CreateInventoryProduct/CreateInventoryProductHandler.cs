using InventoryService.Application.DTOs.Requests.Inventory;
using InventoryService.Application.DTOs.Responses.Inventory;
using InventoryService.Application.Interfaces;
using InventoryService.Domain.Entities;

namespace InventoryService.Application.Features.Inventory.CreateInventoryProduct
{
    public class CreateInventoryProductHandler
    {
        private readonly IUnitOfWork _unitOfWork;

        public CreateInventoryProductHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<InventoryProductResponse> HandleAsync(
            CreateInventoryProductRequest request)
        {
            // Check whether inventory already exists for this product.
            bool alreadyExists = await _unitOfWork.InventoryProducts
                .ExistsAsync(request.ProductId);

            if (alreadyExists)
            {
                throw new InvalidOperationException(
                    "Inventory already exists for this product.");
            }

            // Create the domain entity.
            var inventoryProduct = new InventoryProduct(
                request.ProductId,
                request.InitialQuantity);

            // Add the entity through the repository.
            await _unitOfWork.InventoryProducts
                .AddAsync(inventoryProduct);

            // Commit changes to the database.
            await _unitOfWork.SaveChangesAsync();

            // Return the response DTO.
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

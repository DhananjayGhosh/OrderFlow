
// This is the InventoryController class, which is part of the InventoryService.API.Controllers namespace. It defines a set of endpoints for managing inventory products in an inventory service. The controller uses dependency injection to receive handlers for creating, retrieving, and updating inventory products.

using InventoryService.Application.DTOs.Requests.Inventory;
using InventoryService.Application.Features.Inventory.CreateInventoryProduct;
using InventoryService.Application.Features.Inventory.GetAllInventoryProducts;
using InventoryService.Application.Features.Inventory.GetInventoryProductById;
using InventoryService.Application.Features.Inventory.UpdateInventoryProduct;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace InventoryService.API.Controllers
{
    [Route("api/inventory")]
    [ApiController]
    public class InventoryController : ControllerBase
    {
        private readonly CreateInventoryProductHandler _createHandler;
        private readonly GetInventoryProductByIdHandler _getByIdHandler;
        private readonly GetAllInventoryProductsHandler _getAllHandler;
        private readonly UpdateInventoryProductHandler _updateHandler;

        public InventoryController(
            CreateInventoryProductHandler createHandler,
            GetInventoryProductByIdHandler getByIdHandler,
            GetAllInventoryProductsHandler getAllHandler,
            UpdateInventoryProductHandler updateHandler)
        {
            _createHandler = createHandler;
            _getByIdHandler = getByIdHandler;
            _getAllHandler = getAllHandler;
            _updateHandler = updateHandler;
        }

        // POST: api/Inventory
        [HttpPost]
        public async Task<IActionResult> CreateInventory(
            [FromBody] CreateInventoryProductRequest request)
        {
            var result = await _createHandler.HandleAsync(request);

            return CreatedAtAction(
                nameof(GetInventoryByProductId),
                new { productId = result.ProductId },
                result);
        }

        // GET: api/Inventory
        [HttpGet]
        public async Task<IActionResult> GetAllInventory()
        {
            var result = await _getAllHandler.HandleAsync();

            return Ok(result);
        }

        // GET: api/Inventory/101
        [HttpGet("{productId:int}")]
        public async Task<IActionResult> GetInventoryByProductId(
            int productId)
        {
            var result = await _getByIdHandler.HandleAsync(productId);

            return Ok(result);
        }

        // PUT: api/Inventory/101
        [HttpPut("{productId:int}")]
        public async Task<IActionResult> UpdateInventory(
            int productId,
            [FromBody] UpdateInventoryProductRequest request)
        {
            if (productId != request.ProductId)
                return BadRequest("Route ProductId and request ProductId must match.");

            var result = await _updateHandler.HandleAsync(request);

            return Ok(result);
        }
    }
}


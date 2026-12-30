using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using OrderService.Application.DTOs.Request;
using OrderService.Application.Features.Products.CreateProduct;

namespace OrderService.API.Controllers
{
    [ApiController]
    [Route("api/product")]
    public class ProductsController : ControllerBase
    {
        private readonly CreateProductHandler _createProductHandler;

        public ProductsController(
            CreateProductHandler createProductHandler)
        {
            _createProductHandler = createProductHandler;
        }

        [HttpPost]
        public async Task<IActionResult> CreateProduct(
            [FromBody] CreateProductRequest request)
        {
            var result = await _createProductHandler.HandleAsync(request);

            return CreatedAtAction(
                nameof(CreateProduct),
                new { id = result.ProductId },
                result);
        }
    }
}

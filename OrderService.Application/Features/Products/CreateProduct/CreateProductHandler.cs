using OrderService.Application.DTOs.Request;
using OrderService.Application.DTOs.Response;
using OrderService.Application.Persistance;
using OrderService.Application.Repositories;
using OrderService.Domain.Entities;

namespace OrderService.Application.Features.Products.CreateProduct
{
    public class CreateProductHandler
    {
        private readonly IProductRepository _productRepository;
        private readonly IUnitOfWork _unitOfWork;

        public CreateProductHandler(
            IProductRepository productRepository,
            IUnitOfWork unitOfWork)
        {
            _productRepository = productRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<ProductResponse> HandleAsync(
            CreateProductRequest request)
        {
            if (request == null)
                throw new ArgumentNullException(nameof(request));

            var product = new Product(
                request.Name,
                request.Description,
                request.Price);

            await _productRepository.AddAsync(product);

            await _unitOfWork.SaveChangesAsync();

            return new ProductResponse
            {
                ProductId = product.ProductId,
                Name = product.Name,
                Description = product.Description,
                Price = product.Price
            };
        }
    }
}

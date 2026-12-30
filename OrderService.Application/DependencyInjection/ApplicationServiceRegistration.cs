using Microsoft.Extensions.DependencyInjection;
using OrderService.Application.Features.Orders.CancelOrder;
using OrderService.Application.Features.Orders.CreateOrder;
using OrderService.Application.Features.Orders.GetOrderById;
using OrderService.Application.Features.Orders.MarkOrderFailed;
using OrderService.Application.Features.Orders.MarkStockReservationSucceeded;
using OrderService.Application.Features.Products.CreateProduct;

namespace OrderService.Application.DependencyInjection
{
    public static class ApplicationServiceRegistration
    {
        public static IServiceCollection AddApplication(
        this IServiceCollection services)
        {
            services.AddScoped<CreateProductHandler>();
            services.AddScoped<CreateOrderHandler>();
            services.AddScoped<GetOrderByIdHandler>();
            services.AddScoped<CancelOrderHandler>();
            services.AddScoped<MarkStockReservationSucceededHandler>();
            services.AddScoped<MarkOrderFailedHandler>();

            return services;
        }
    }
}

using InventoryService.Application.Features.Inventory.CreateInventoryProduct;
using InventoryService.Application.Features.Inventory.GetAllInventoryProducts;
using InventoryService.Application.Features.Inventory.GetInventoryProductById;
using InventoryService.Application.Features.Inventory.UpdateInventoryProduct;
using InventoryService.Application.Features.Reservations.ConfirmReservation;
using InventoryService.Application.Features.Reservations.GetReservationByOrderId;
using InventoryService.Application.Features.Reservations.ReleaseStock;
using InventoryService.Application.Features.Reservations.ReserveStock;
using Microsoft.Extensions.DependencyInjection;

namespace InventoryService.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(
            this IServiceCollection services)
        {
            // Application services and handlers
            // will be registered here.

            // Inventory handlers
            services.AddScoped<CreateInventoryProductHandler>();
            services.AddScoped<GetInventoryProductByIdHandler>();
            services.AddScoped<GetAllInventoryProductsHandler>();
            services.AddScoped<UpdateInventoryProductHandler>();

            // Reservation handlers
            services.AddScoped<ReserveStockHandler>();
            services.AddScoped<ConfirmReservationHandler>();
            services.AddScoped<ReleaseStockHandler>();
            services.AddScoped<GetReservationByOrderIdHandler>();

            return services;
        }
    }
}

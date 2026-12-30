using InventoryService.Application.Interfaces;
using InventoryService.Application.Interfaces.Repositories;
using InventoryService.Infrastructure.Persistence;
using InventoryService.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace InventoryService.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
        {
            // PostgreSQL database configuration
            services.AddDbContext<InventoryDbContext>(options =>
                options.UseNpgsql(
                    configuration.GetConnectionString("InventoryDb")));

            // Repository registrations
            services.AddScoped<IInventoryProductRepository,
                InventoryProductRepository>();

            services.AddScoped<IStockReservationRepository,
                StockReservationRepository>();

            // Unit of Work registration
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            return services;
        }
    }
}


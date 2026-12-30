using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using OrderService.Application.Messaging;
using OrderService.Application.Persistance;
using OrderService.Application.Repositories;
using OrderService.Infrastructure.Messaging;
using OrderService.Infrastructure.Persistence.Context;
using OrderService.Infrastructure.Persistence.Repositories;

namespace OrderService.Infrastructure.DependencyInjection
{
    public static class InfrastructureServiceRegistration
    {
        public static IServiceCollection AddInfrastructure(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            var connectionString =
                configuration.GetConnectionString("OrderFlowConnection");

            if (string.IsNullOrWhiteSpace(connectionString))
            {
                throw new InvalidOperationException(
                    "OrderFlowConnection connection string is missing.");
            }

            services.AddDbContext<OrderDbContext>(options =>
            {
                options.UseMySql(
                    connectionString,
                    ServerVersion.AutoDetect(connectionString));
            });

            services.AddScoped<IProductRepository, ProductRepository>();

            services.AddScoped<IOrderRepository, OrderRepository>();

            services.AddScoped<IOutboxRepository, OutboxRepository>();
            services.AddHostedService<OutboxBackgroundService>();

            services.AddScoped<IUnitOfWork>(provider =>
                provider.GetRequiredService<OrderDbContext>());

            services.AddScoped<IMessagePublisher, MassTransitMessagePublisher>();

            return services;
        }
    }
}

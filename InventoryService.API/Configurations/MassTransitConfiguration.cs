
using InventoryService.API.Consumers;
using MassTransit;

namespace InventoryService.API.Configurations
{
    public static class MassTransitConfiguration
    {
        public static IServiceCollection AddMessaging(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddMassTransit(x =>
            {
                // Register all InventoryService consumers
                x.AddConsumer<ReserveStockRequestedConsumer>();
                x.AddConsumer<ReleaseStockRequestedConsumer>();

                // Configure RabbitMQ
                x.UsingRabbitMq((context, cfg) =>
                {
                    cfg.Host(
                        configuration["RabbitMQ:Host"]!,
                        configuration["RabbitMQ:VirtualHost"]!,
                        h =>
                        {
                            h.Username(configuration["RabbitMQ:Username"]!);
                            h.Password(configuration["RabbitMQ:Password"]!);
                        });

                    // Stock reservation queue
                    cfg.ReceiveEndpoint(
                        "inventory-reserve-stock-queue",
                        e =>
                        {
                            e.ConfigureConsumer<
                                ReserveStockRequestedConsumer>(context);
                        });

                    // Stock release queue (compensation)
                    cfg.ReceiveEndpoint(
                        "inventory-release-stock-queue",
                        e =>
                        {
                            e.ConfigureConsumer<
                                ReleaseStockRequestedConsumer>(context);
                        });
                });
            });

            return services;
        }
    }
}

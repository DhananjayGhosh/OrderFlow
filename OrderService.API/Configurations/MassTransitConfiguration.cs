
using MassTransit;
using OrderService.API.Consumers;

namespace OrderService.API.Configurations
{
    public static class MassTransitConfiguration
    {
        public static IServiceCollection AddMessaging(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            services.AddMassTransit(x =>
            {
                x.AddConsumer<StockReservationSucceededConsumer>();
                x.AddConsumer<StockReservationFailedConsumer>();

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

                    cfg.ReceiveEndpoint(
                        "order-stock-reservation-succeeded-queue",
                        e =>
                        {
                            // Process one message at a time
                            e.PrefetchCount = 1;
                            e.ConcurrentMessageLimit = 1;

                            e.ConfigureConsumer<
                                StockReservationSucceededConsumer>(context);

                            e.ConfigureConsumer<
                                StockReservationFailedConsumer>(context);
                        });
                });
            });

            return services;
        }
    }
}

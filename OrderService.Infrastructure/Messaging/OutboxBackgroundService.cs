
using System.Text.Json;
using MassTransit;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using OrderFlow.Contracts.Inventory;
using OrderService.Application.Persistance;
using OrderService.Application.Repositories;

namespace OrderService.Infrastructure.Messaging
{
    public class OutboxBackgroundService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<OutboxBackgroundService> _logger;

        public OutboxBackgroundService(
            IServiceScopeFactory scopeFactory,
            ILogger<OutboxBackgroundService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(
            CancellationToken stoppingToken)
        {
            _logger.LogInformation(
                "Outbox Background Service started.");

            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    await ProcessPendingMessagesAsync(stoppingToken);
                }
                catch (OperationCanceledException)
                    when (stoppingToken.IsCancellationRequested)
                {
                    break;
                }
                catch (Exception ex)
                {
                    _logger.LogError(
                        ex,
                        "Error occurred while processing Outbox messages.");
                }

                await Task.Delay(
                    TimeSpan.FromSeconds(5),
                    stoppingToken);
            }
        }

        private async Task ProcessPendingMessagesAsync(
            CancellationToken stoppingToken)
        {
            using var scope = _scopeFactory.CreateScope();

            var outboxRepository =
                scope.ServiceProvider.GetRequiredService<IOutboxRepository>();

            var unitOfWork =
                scope.ServiceProvider.GetRequiredService<IUnitOfWork>();

            // Resolve scoped MassTransit publisher inside this scope.
            var publishEndpoint =
                scope.ServiceProvider.GetRequiredService<IPublishEndpoint>();

            var messages =
                await outboxRepository.GetPendingMessagesAsync();

            foreach (var outboxMessage in messages)
            {
                stoppingToken.ThrowIfCancellationRequested();

                try
                {
                    var messageType =
                        typeof(ReserveStockRequested).Assembly.GetType(
                            outboxMessage.Type);

                    if (messageType == null)
                    {
                        throw new InvalidOperationException(
                            $"Message type not found: {outboxMessage.Type}");
                    }

                    var message = JsonSerializer.Deserialize(
                        outboxMessage.Content,
                        messageType);

                    if (message == null)
                    {
                        throw new InvalidOperationException(
                            "Outbox message deserialization returned null.");
                    }

                    await publishEndpoint.Publish(
                        message,
                        messageType,
                        stoppingToken);

                    outboxMessage.MarkAsProcessed();

                    await outboxRepository.UpdateAsync(outboxMessage);
                    await unitOfWork.SaveChangesAsync(stoppingToken);

                    _logger.LogInformation(
                        "Outbox message {MessageId} published successfully.",
                        outboxMessage.Id);
                }
                catch (OperationCanceledException)
                    when (stoppingToken.IsCancellationRequested)
                {
                    throw;
                }
                catch (Exception ex)
                {
                    outboxMessage.MarkAsFailed(ex.Message);

                    await outboxRepository.UpdateAsync(outboxMessage);
                    await unitOfWork.SaveChangesAsync(stoppingToken);

                    _logger.LogError(
                        ex,
                        "Failed to publish Outbox message {MessageId}.",
                        outboxMessage.Id);
                }
            }
        }
    }
}

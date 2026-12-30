using MassTransit;
using OrderService.Application.Messaging;

namespace OrderService.Infrastructure.Messaging
{
    public class MassTransitMessagePublisher : IMessagePublisher
    {
        private readonly IPublishEndpoint _publishEndpoint;

        public MassTransitMessagePublisher(IPublishEndpoint publishEndpoint)
        {
            _publishEndpoint = publishEndpoint;
        }

        public async Task PublishAsync<TMessage>(
            TMessage message,
            CancellationToken cancellationToken = default)
            where TMessage : class
        {
            await _publishEndpoint.Publish(
                message,
                cancellationToken);
        }
    }
}

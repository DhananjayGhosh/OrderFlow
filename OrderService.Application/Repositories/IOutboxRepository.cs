using OrderService.Domain.Entities;

namespace OrderService.Application.Repositories
{

        public interface IOutboxRepository
        {
            Task AddAsync(OutboxMessage message);

           Task<List<OutboxMessage>> GetPendingMessagesAsync();

           Task UpdateAsync(OutboxMessage message);

        }
    
}

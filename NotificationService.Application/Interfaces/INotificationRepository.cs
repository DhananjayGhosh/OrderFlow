
using NotificationService.Domain.Entities;

namespace NotificationService.Application.Interfaces
{
    public interface INotificationRepository
    {
        Task AddAsync(Notification notification);

        Task<Notification?> GetByIdAsync(int id);

        Task<IEnumerable<Notification>> GetByCustomerIdAsync(
            int customerId);

        Task<IEnumerable<Notification>> GetUnreadByCustomerIdAsync(
            int customerId);

        Task<Notification?> GetByIdAndCustomerIdAsync(
        int notificationId,
        int customerId);
    }
}

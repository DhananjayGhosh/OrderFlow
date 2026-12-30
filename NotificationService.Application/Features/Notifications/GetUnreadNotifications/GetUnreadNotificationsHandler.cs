using NotificationService.Application.DTOs.Requests;
using NotificationService.Application.DTOs.Responses;
using NotificationService.Application.Interfaces;

namespace NotificationService.Application.Features.Notifications.GetUnreadNotifications
{
    public class GetUnreadNotificationsHandler
    {
        private readonly INotificationRepository _notificationRepository;

        public GetUnreadNotificationsHandler(
            INotificationRepository notificationRepository)
        {
            _notificationRepository = notificationRepository;
        }

        public async Task<List<GetUnreadNotificationsResponse>> HandleAsync(
            GetUnreadNotificationsRequest request)
        {
            var notifications =
                await _notificationRepository.GetUnreadByCustomerIdAsync(
                    request.CustomerId);

            return notifications.Select(notification =>
                new GetUnreadNotificationsResponse
                {
                    Id = notification.Id,
                    CustomerId = notification.CustomerId,
                    OrderId = notification.OrderId,
                    Title = notification.Title,
                    Message = notification.Message,
                    NotificationType = notification.NotificationType,
                    IsRead = notification.IsRead,
                    CreatedAt = notification.CreatedAt
                }).ToList();
        }
    }
}

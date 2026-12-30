using NotificationService.Application.DTOs.Requests;
using NotificationService.Application.DTOs.Responses;
using NotificationService.Application.Interfaces;

namespace NotificationService.Application.Features.Notifications.GetNotifications
{
    public class GetNotificationsHandler
    {
        private readonly INotificationRepository _notificationRepository;

        public GetNotificationsHandler(
            INotificationRepository notificationRepository)
        {
            _notificationRepository = notificationRepository;
        }

        public async Task<List<GetNotificationsResponse>> HandleAsync(
            GetNotificationsRequest request)
        {
            var notifications =
                await _notificationRepository.GetByCustomerIdAsync(
                    request.CustomerId);

            return notifications.Select(notification =>
                new GetNotificationsResponse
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
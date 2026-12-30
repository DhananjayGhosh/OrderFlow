using NotificationService.Application.DTOs.Requests;
using NotificationService.Application.DTOs.Responses;
using NotificationService.Application.Interfaces;

namespace NotificationService.Application.Features.Notifications.MarkAsRead
{
    public class MarkAsReadHandler
    {
        private readonly INotificationRepository _notificationRepository;
        private readonly IUnitOfWork _unitOfWork;

        public MarkAsReadHandler(
            INotificationRepository notificationRepository,
            IUnitOfWork unitOfWork)
        {
            _notificationRepository = notificationRepository;
            _unitOfWork = unitOfWork;
        }

        public async Task<MarkAsReadResponse> HandleAsync(
            MarkAsReadRequest request)
        {
            var notification =
                await _notificationRepository.GetByIdAndCustomerIdAsync(
                    request.NotificationId,
                    request.CustomerId);

            if (notification == null)
            {
                throw new KeyNotFoundException(
                    "Notification not found for this customer.");
            }

            notification.MarkAsRead();

            await _unitOfWork.SaveChangesAsync();

            return new MarkAsReadResponse
            {
                NotificationId = notification.Id,
                IsRead = notification.IsRead,
                Message = "Notification marked as read successfully."
            };
        }
    }
}
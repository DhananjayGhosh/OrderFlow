
using NotificationService.Domain.Enums;

namespace NotificationService.Domain.Entities
{
    public class Notification
    {
        public int Id { get; private set; }

        public int CustomerId { get; private set; }

        public int OrderId { get; private set; }

        public string Title { get; private set; } = string.Empty;

        public string Message { get; private set; } = string.Empty;

        public NotificationType NotificationType { get; private set; }

        public bool IsRead { get; private set; }

        public DateTime CreatedAt { get; private set; }

        // EF Core constructor
        private Notification()
        {
        }

        // Create notification
        public Notification(
            int customerId,
            int orderId,
            string title,
            string message,
            NotificationType notificationType)
        {
            CustomerId = customerId;
            OrderId = orderId;
            Title = title;
            Message = message;
            NotificationType = notificationType;
            IsRead = false;
            CreatedAt = DateTime.Now;
        }

        // Mark notification as read
        public void MarkAsRead()
        {
            IsRead = true;
        }
    }
}

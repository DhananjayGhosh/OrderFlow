namespace NotificationService.Application.DTOs.Requests
{
    public class MarkAsReadRequest
    {
        public int NotificationId { get; set; }

        public int CustomerId { get; set; }
    }
}

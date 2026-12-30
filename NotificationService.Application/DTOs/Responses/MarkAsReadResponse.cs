namespace NotificationService.Application.DTOs.Responses
{
    public class MarkAsReadResponse
    {
        public int NotificationId { get; set; }

        public bool IsRead { get; set; }

        public string Message { get; set; } = string.Empty;
    }
}

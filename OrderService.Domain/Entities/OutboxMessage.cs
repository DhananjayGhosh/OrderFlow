
namespace OrderService.Domain.Entities
{
    public class OutboxMessage
    {
        public int Id { get; private set; }

        public string Type { get; private set; } = string.Empty;

        public string Content { get; private set; } = string.Empty;

        public DateTime OccurredOn { get; private set; }

        public DateTime? ProcessedOn { get; private set; }

        public string? Error { get; private set; }

        private OutboxMessage()
        {
        }

        public OutboxMessage(string type, string content)
        {
            if (string.IsNullOrWhiteSpace(type))
                throw new ArgumentException("Message type is required.");

            if (string.IsNullOrWhiteSpace(content))
                throw new ArgumentException("Message content is required.");

            Type = type;
            Content = content;
            OccurredOn = DateTime.Now;
        }

        public void MarkAsProcessed()
        {
            ProcessedOn = DateTime.Now;
            Error = null;
        }

        public void MarkAsFailed(string error)
        {
            Error = error;
        }
    }
}

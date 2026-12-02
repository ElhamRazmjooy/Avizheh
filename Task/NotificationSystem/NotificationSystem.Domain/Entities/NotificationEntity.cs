using NotificationSystem.Domain.Enums;

namespace NotificationSystem.Domain.Entities
{
    public class NotificationEntity
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string Receiver { get; set; } = string.Empty;
        public NotificationType Type { get; set; }
        public NotificationStatus Status { get; set; }
        public int RetryCount { get; set; }
        public ICollection<NotificationAttemptEntity> Attempts { get; set; } = new List<NotificationAttemptEntity>();
    }
}

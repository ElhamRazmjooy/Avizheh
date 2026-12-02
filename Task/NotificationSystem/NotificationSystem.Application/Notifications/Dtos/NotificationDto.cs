using NotificationSystem.Domain.Enums;

namespace NotificationSystem.Application.Notifications.Dtos
{
    public class NotificationDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; }
        public string Message { get; set; }
        public string Receiver { get; set; }
        public NotificationType Type { get; set; }
        public NotificationStatus Status { get; set; }
        public int RetryCount { get; set; }
        public List<NotificationAttemptDto> Attempts { get; set; }
    }
}

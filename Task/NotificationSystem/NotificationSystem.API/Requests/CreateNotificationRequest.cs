using NotificationSystem.Domain.Enums;

namespace NotificationSystem.API.Requsts
{
    public class CreateNotificationRequest
    {
        public string Title { get; set; }
        public string Message { get; set; }
        public string Receiver { get; set; }
        public NotificationType Type { get; set; }
    }
}

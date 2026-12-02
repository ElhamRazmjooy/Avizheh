using NotificationSystem.Domain.Enums;

namespace NotificationSystem.API.Requsts
{
    public class GetAllNotificationsRequest
    {
        public NotificationStatus? Status { get; set; }
        public int? MaxRetryCount { get; set; }
    }
}